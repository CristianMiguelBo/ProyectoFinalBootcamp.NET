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
    }
}