using System;
using System.Linq;
using System.Threading.Tasks;
using DietNET.DAL;
using DietNET.Models;
using DietNET.Models.ViewModels;
using DietNET.Tools;

namespace DietNET.Services
{
    public class RecetaService
    {
        private readonly DietNetContext _context;
        private readonly RecetaDAL _recetaDAL;
        private readonly PasosRecetaDAL _pasosDal;
        private readonly RecetasIngredientesDAL _ingredientesDal;
        private readonly RecetaTipoComidasDAL _tiposDal;

        public RecetaService(DietNetContext context)
        {
            _context = context;
            _recetaDAL = new RecetaDAL(context);
            _pasosDal = new PasosRecetaDAL(context);
            _ingredientesDal = new RecetasIngredientesDAL(context);
            _tiposDal = new RecetaTipoComidasDAL(context);
        }

        public async Task<(bool Success, string ErrorMessage)> CrearRecetaTransactionalAsync(CrearRecetaViewModel model, int usuarioId)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            var imgPath = await FilesHelper.UploadImage(model.ImagenReceta, ImageFolder.Receta);
            if (string.IsNullOrEmpty(imgPath))
                return (false, "Error al subir la imagen.");

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var newReceta = new Receta
                {
                    FkidUsuario = usuarioId,
                    Titulo = model.Titulo,
                    Descripcion = model.Descripcion,
                    TiempoPreparacionMin = model.TiempoPreparacionMin,
                    Comensales = model.Comensales,
                    MeGusta = 0,
                    ImgRecetaRuta = imgPath,
                    FkidDificultad = null,
                    EsPublica = true
                };

                // Añadir receta y guardar para obtener Id
                await _recetaDAL.CreateRecetaAsync(newReceta, save: false);
                await _recetaDAL.SaveChangesAsync(); // obtiene IdReceta

                // Validaciones
                if (model.Pasos == null || model.Pasos.Count == 0)
                    throw new InvalidOperationException("No se han proporcionado pasos para la receta.");

                if (model.Ingredietes == null || model.Ingredietes.Count == 0)
                    throw new InvalidOperationException("No se han proporcionado ingredientes para la receta.");

                if (model.Unidades == null || model.Unidades.Count == 0)
                    throw new InvalidOperationException("No se han proporcionado unidades para los ingredientes.");

                if (model.Cantidades == null || model.Cantidades.Count == 0)
                    throw new InvalidOperationException("No se han proporcionado cantidades para los ingredientes.");

                if (model.TiposComida == null || model.TiposComida.Count == 0)
                    throw new InvalidOperationException("No se han seleccionado tipos de comida.");

                // Pasos
                for (int i = 0; i < model.Pasos.Count; i++)
                {
                    var paso = new PasoReceta
                    {
                        FkidReceta = newReceta.IdReceta,
                        DescripcionPaso = model.Pasos[i],
                        Paso = i + 1
                    };
                    await _pasosDal.CreatePasosRecetaAsync(paso, save: false);
                }

                // Ingredientes
                if (model.Ingredietes.Count != model.Unidades.Count || model.Ingredietes.Count != model.Cantidades.Count)
                    throw new InvalidOperationException("Los arrays de ingredientes, unidades y cantidades deben coincidir en longitud.");

                for (int i = 0; i < model.Ingredietes.Count; i++)
                {
                    var ri = new RecetaIngrediente
                    {
                        FkidReceta = newReceta.IdReceta,
                        FkidIngrediente = model.Ingredietes[i],
                        Cantidad = model.Cantidades[i],
                        FkidUnidad = model.Unidades[i]
                    };
                    await _ingredientesDal.CreateRecetasIngredientesAsync(ri, save: false);
                }

                // Tipos de comida
                for (int i = 0; i < model.TiposComida.Count; i++)
                {
                    var rtc = new RecetaTipoComida
                    {
                        FkidReceta = newReceta.IdReceta,
                        FkidTipoComida = model.TiposComida[i]
                    };
                    await _tiposDal.CreateRecetaTipoComidaAsync(rtc, save: false);
                }

                // Guardar todo y confirmar transaccion
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return (true, null);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                // borrar imagen si hay fallo
                try { await FilesHelper.DeleteImage(imgPath, ImageFolder.Receta); } catch { }
                return (false, ex.Message);
            }
        }


        public async Task<(bool Success, string ErrorMessage)> EditarRecetaTransactionalAsync(EditarRecetaViewModel model, int usuarioId)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            // Subir nueva imagen solo si llega una
            string newImgPath = null;
            if (model.ImagenReceta != null)
            {
                newImgPath = await FilesHelper.UploadImage(model.ImagenReceta, ImageFolder.Receta);
                if (string.IsNullOrEmpty(newImgPath))
                    return (false, "Error al subir la nueva imagen.");
            }

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                // Cargar receta completa
                var receta = _recetaDAL.GetRecetaByIdSmall(model.IdReceta);
                if (receta == null)
                    return (false, "Receta no encontrada.");

                if (receta.FkidUsuario != usuarioId)
                    return (false, "No autorizado para editar esta receta.");

                var oldImgPath = receta.ImgRecetaRuta;

                // ---------- VALIDACIONES BASE ----------
                if (model.Pasos == null || model.Pasos.Count == 0)
                    throw new InvalidOperationException("No se han proporcionado pasos para la receta.");

                if (model.Ingredietes == null || model.Ingredietes.Count == 0)
                    throw new InvalidOperationException("No se han proporcionado ingredientes para la receta.");

                if (model.Unidades == null || model.Unidades.Count == 0)
                    throw new InvalidOperationException("No se han proporcionado unidades para los ingredientes.");

                if (model.Cantidades == null || model.Cantidades.Count == 0)
                    throw new InvalidOperationException("No se han proporcionado cantidades para los ingredientes.");

                if (model.TiposComida == null || model.TiposComida.Count == 0)
                    throw new InvalidOperationException("No se han seleccionado tipos de comida.");

                if (model.Ingredietes.Count != model.Unidades.Count || model.Ingredietes.Count != model.Cantidades.Count)
                    throw new InvalidOperationException("Los arrays de ingredientes, unidades y cantidades deben coincidir en longitud.");

                // ---------- CAMPOS ESCALARES: actualizar solo si cambian ----------
                var recetaChanged = false;

                if (!string.Equals(receta.Titulo?.Trim(), model.Titulo?.Trim(), StringComparison.Ordinal))
                {
                    receta.Titulo = model.Titulo?.Trim();
                    recetaChanged = true;
                }

                if (!string.Equals(receta.Descripcion?.Trim(), model.Descripcion?.Trim(), StringComparison.Ordinal))
                {
                    receta.Descripcion = model.Descripcion?.Trim();
                    recetaChanged = true;
                }

                if (receta.TiempoPreparacionMin != model.TiempoPreparacionMin)
                {
                    receta.TiempoPreparacionMin = model.TiempoPreparacionMin;
                    recetaChanged = true;
                }

                if (receta.Comensales != model.Comensales)
                {
                    receta.Comensales = model.Comensales;
                    recetaChanged = true;
                }

                if (!string.IsNullOrEmpty(newImgPath))
                {
                    receta.ImgRecetaRuta = newImgPath;
                    recetaChanged = true;
                }

                if (recetaChanged)
                    _recetaDAL.UpdateReceta(receta);

                // ---------- PASOS: actualizar de forma granular ----------
                var existingPasos = _pasosDal.GetPasosRecetaByIdReceta(receta.IdReceta)
                                             .OrderBy(p => p.Paso)
                                             .ToList();
                var incomingPasos = model.Pasos ?? new List<string>();

                int common = Math.Min(existingPasos.Count, incomingPasos.Count);

                // actualizar los pasos comunes
                for (int i = 0; i < common; i++)
                {
                    var ex = existingPasos[i];
                    var newText = incomingPasos[i]?.Trim();
                    if (!string.Equals(ex.DescripcionPaso?.Trim(), newText, StringComparison.Ordinal))
                    {
                        ex.DescripcionPaso = newText;
                        ex.Paso = i + 1;
                        _pasosDal.UpdatePasosReceta(ex);
                    }
                    else if (ex.Paso != i + 1)
                    {
                        // sólo reordenar número de paso si ha cambiado
                        ex.Paso = i + 1;
                        _pasosDal.UpdatePasosReceta(ex);
                    }
                }

                // eliminar pasos extra existentes (si hay más en BD que en entrada)
                if (existingPasos.Count > incomingPasos.Count)
                {
                    for (int i = incomingPasos.Count; i < existingPasos.Count; i++)
                    {
                        _pasosDal.DeletePasosReceta(existingPasos[i]);
                    }
                }

                // crear pasos nuevos (si hay más en entrada que en BD)
                if (incomingPasos.Count > existingPasos.Count)
                {
                    for (int i = existingPasos.Count; i < incomingPasos.Count; i++)
                    {
                        var paso = new PasoReceta
                        {
                            FkidReceta = receta.IdReceta,
                            DescripcionPaso = incomingPasos[i],
                            Paso = i + 1
                        };
                        await _pasosDal.CreatePasosRecetaAsync(paso, save: false);
                    }
                }

                // ---------- INGREDIENTES: comparar y solo recrear si difieren ----------
                var existingRi = _ingredientesDal.GetRecetaIngredientesByRecetaId(receta.IdReceta) ?? new List<RecetaIngrediente>();
                bool ingredientesIguales = false;

                if (existingRi.Count == model.Ingredietes.Count)
                {
                    ingredientesIguales = true;
                    for (int i = 0; i < existingRi.Count; i++)
                    {
                        var ex = existingRi[i];
                        if (ex.FkidIngrediente != model.Ingredietes[i] ||
                            ex.FkidUnidad != model.Unidades[i] ||
                            ex.Cantidad != model.Cantidades[i])
                        {
                            ingredientesIguales = false;
                            break;
                        }
                    }
                }

                if (!ingredientesIguales)
                {
                    // eliminar todos y volver a crear (los DAL actuales no tienen delete unitario)
                    _ingredientesDal.DeleteRecetaIngredienteByRecetaId(receta.IdReceta);
                    for (int i = 0; i < model.Ingredietes.Count; i++)
                    {
                        var ri = new RecetaIngrediente
                        {
                            FkidReceta = receta.IdReceta,
                            FkidIngrediente = model.Ingredietes[i],
                            Cantidad = model.Cantidades[i],
                            FkidUnidad = model.Unidades[i]
                        };
                        await _ingredientesDal.CreateRecetasIngredientesAsync(ri, save: false);
                    }
                }

                // ---------- TIPOS DE COMIDA: comparar y solo recrear si difieren ----------
                var existingTipos = _tiposDal.GetRecetaTipoComidasByRecetaId(receta.IdReceta) ?? new List<RecetaTipoComida>();
                var existingTipoIds = existingTipos.Select(t => t.FkidTipoComida).OrderBy(x => x).ToArray();
                var incomingTipoIds = (model.TiposComida ?? new List<int>()).OrderBy(x => x).ToArray();

                bool tiposIguales = existingTipoIds.SequenceEqual(incomingTipoIds);

                if (!tiposIguales)
                {
                    _tiposDal.DeleteRecetaTipoComidasByRecetaId(receta.IdReceta);
                    foreach (var tipoId in model.TiposComida)
                    {
                        var rtc = new RecetaTipoComida
                        {
                            FkidReceta = receta.IdReceta,
                            FkidTipoComida = tipoId
                        };
                        await _tiposDal.CreateRecetaTipoComidaAsync(rtc, save: false);
                    }
                }

                // Guardar todo y confirmar transacción
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                // borrar imagen antigua solo si se subió nueva y la antigua existía
                if (!string.IsNullOrEmpty(newImgPath) && !string.IsNullOrEmpty(oldImgPath))
                {
                    try { await FilesHelper.DeleteImage(oldImgPath, ImageFolder.Receta); } catch { }
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();

                // eliminar la nueva imagen subida si fallo
                if (!string.IsNullOrEmpty(newImgPath))
                {
                    try { await FilesHelper.DeleteImage(newImgPath, ImageFolder.Receta); } catch { }
                }

                return (false, ex.Message);
            }
        }
    }
}