using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DietNET.Migrations
{
    /// <inheritdoc />
    public partial class PrimeraMigracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alergenos",
                columns: table => new
                {
                    IdAlergeno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescripcionAlergeno = table.Column<string>(type: "nchar(30)", fixedLength: true, maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Alergeno__BCA6ED54B4BB101F", x => x.IdAlergeno);
                });

            migrationBuilder.CreateTable(
                name: "CategoriaIngredientes",
                columns: table => new
                {
                    IdCategoriaIngredientes = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescripcionCategoriaIngredientes = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Categori__6987132C69227F7E", x => x.IdCategoriaIngredientes);
                });

            migrationBuilder.CreateTable(
                name: "DiaSemanas",
                columns: table => new
                {
                    IdDiaSemana = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescripcionDiaSemana = table.Column<string>(type: "nchar(30)", fixedLength: true, maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DiaSeman__7A209B4E0918FCF5", x => x.IdDiaSemana);
                });

            migrationBuilder.CreateTable(
                name: "Dificultades",
                columns: table => new
                {
                    IdDificultad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescripcionDificultad = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Dificult__EAAC33158610F52E", x => x.IdDificultad);
                });

            migrationBuilder.CreateTable(
                name: "Restricciones",
                columns: table => new
                {
                    IdRestriccion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreRestriccion = table.Column<string>(type: "nchar(20)", fixedLength: true, maxLength: 20, nullable: true),
                    DescripcionRestriccion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Restricc__B237C62CA5C0A58F", x => x.IdRestriccion);
                });

            migrationBuilder.CreateTable(
                name: "TipoComidas",
                columns: table => new
                {
                    IdTipoComida = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescripcionTipoComida = table.Column<string>(type: "nchar(40)", fixedLength: true, maxLength: 40, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TipoComi__D51C8A9485A5215C", x => x.IdTipoComida);
                });

            migrationBuilder.CreateTable(
                name: "Unidades",
                columns: table => new
                {
                    IdUnidad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DescripcionUnidad = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Unidad__437725E63845E86C", x => x.IdUnidad);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    EmailUsuario = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    FotoPerfil = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    FechaRegistroUsuario = table.Column<DateOnly>(type: "date", nullable: true),
                    ObjetivoCalUsuario = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Usuario__5B65BF97ECCA8AD7", x => x.IdUsuario);
                });

            migrationBuilder.CreateTable(
                name: "Ingredientes",
                columns: table => new
                {
                    IdIngredientes = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreIngredientes = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    KCalX100gr = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    FKIdCategoriaIngredientes = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Ingredie__D74B368B8BCEB32F", x => x.IdIngredientes);
                    table.ForeignKey(
                        name: "FK__Ingredien__FKIdC__4AB81AF0",
                        column: x => x.FKIdCategoriaIngredientes,
                        principalTable: "CategoriaIngredientes",
                        principalColumn: "IdCategoriaIngredientes");
                });

            migrationBuilder.CreateTable(
                name: "CategoriaIngredienteRestricciones",
                columns: table => new
                {
                    IdCategoriaIngredienteRestriccion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdCategoriaIngrediente = table.Column<int>(type: "int", nullable: false),
                    FKIdRestriccion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Categori__329B195EC9F4AFDB", x => x.IdCategoriaIngredienteRestriccion);
                    table.ForeignKey(
                        name: "FK__Categoria__FKIdC__72C60C4A",
                        column: x => x.FKIdCategoriaIngrediente,
                        principalTable: "CategoriaIngredientes",
                        principalColumn: "IdCategoriaIngredientes");
                    table.ForeignKey(
                        name: "FK__Categoria__FKIdR__73BA3083",
                        column: x => x.FKIdRestriccion,
                        principalTable: "Restricciones",
                        principalColumn: "IdRestriccion");
                });

            migrationBuilder.CreateTable(
                name: "PlanSemanal",
                columns: table => new
                {
                    IdPlanSemanal = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdUsuario = table.Column<int>(type: "int", nullable: true),
                    InicioSemana = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PlanSema__B3AEE575EE86AE53", x => x.IdPlanSemanal);
                    table.ForeignKey(
                        name: "FK__PlanSeman__FKIdU__398D8EEE",
                        column: x => x.FKIdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "Recetas",
                columns: table => new
                {
                    IdReceta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdUsuario = table.Column<int>(type: "int", nullable: true),
                    Titulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TiempoPreparacionMin = table.Column<int>(type: "int", nullable: true),
                    Comensales = table.Column<int>(type: "int", nullable: true),
                    MeGusta = table.Column<int>(type: "int", nullable: true),
                    ImgRecetaRuta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FKIdDificultad = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Receta__2CEFF1578B4461B9", x => x.IdReceta);
                    table.ForeignKey(
                        name: "FK__Receta__FKIdDifi__4316F928",
                        column: x => x.FKIdDificultad,
                        principalTable: "Dificultades",
                        principalColumn: "IdDificultad");
                    table.ForeignKey(
                        name: "FK__Receta__FKIdUsua__4222D4EF",
                        column: x => x.FKIdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "UsuarioAlergenos",
                columns: table => new
                {
                    IdUsuarioAlergeno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdUsuario = table.Column<int>(type: "int", nullable: false),
                    FKIdAlergeno = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__UsuarioA__60D486F59C4572D0", x => x.IdUsuarioAlergeno);
                    table.ForeignKey(
                        name: "FK__UsuarioAl__FKIdA__6477ECF3",
                        column: x => x.FKIdAlergeno,
                        principalTable: "Alergenos",
                        principalColumn: "IdAlergeno");
                    table.ForeignKey(
                        name: "FK__UsuarioAl__FKIdU__6383C8BA",
                        column: x => x.FKIdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "UsuarioRestricciones",
                columns: table => new
                {
                    IdUsuarioRestriccion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdUsuario = table.Column<int>(type: "int", nullable: false),
                    FKIdRestriccion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__UsuarioR__391569296F292FE3", x => x.IdUsuarioRestriccion);
                    table.ForeignKey(
                        name: "FK__UsuarioRe__FKIdR__68487DD7",
                        column: x => x.FKIdRestriccion,
                        principalTable: "Restricciones",
                        principalColumn: "IdRestriccion");
                    table.ForeignKey(
                        name: "FK__UsuarioRe__FKIdU__6754599E",
                        column: x => x.FKIdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "AlergenoIngredientes",
                columns: table => new
                {
                    IdAlergenoIngrediente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdAlergeno = table.Column<int>(type: "int", nullable: false),
                    FKIdIngrediente = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Alergeno__207DAE6DED83069A", x => x.IdAlergenoIngrediente);
                    table.ForeignKey(
                        name: "FK__AlergenoI__FKIdA__6EF57B66",
                        column: x => x.FKIdAlergeno,
                        principalTable: "Alergenos",
                        principalColumn: "IdAlergeno");
                    table.ForeignKey(
                        name: "FK__AlergenoI__FKIdI__6FE99F9F",
                        column: x => x.FKIdIngrediente,
                        principalTable: "Ingredientes",
                        principalColumn: "IdIngredientes");
                });

            migrationBuilder.CreateTable(
                name: "IngredienteCategoriaIngredientes",
                columns: table => new
                {
                    IdIngredienteCategoriaIngrediente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdIngrediente = table.Column<int>(type: "int", nullable: false),
                    FKIdCategoriaIngrediente = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Ingredie__948F7627FEDF2F89", x => x.IdIngredienteCategoriaIngrediente);
                    table.ForeignKey(
                        name: "FK__Ingredien__FKIdC__778AC167",
                        column: x => x.FKIdCategoriaIngrediente,
                        principalTable: "CategoriaIngredientes",
                        principalColumn: "IdCategoriaIngredientes");
                    table.ForeignKey(
                        name: "FK__Ingredien__FKIdI__76969D2E",
                        column: x => x.FKIdIngrediente,
                        principalTable: "Ingredientes",
                        principalColumn: "IdIngredientes");
                });

            migrationBuilder.CreateTable(
                name: "EntradaPlanes",
                columns: table => new
                {
                    IdEntradaPlan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKPlanSemanal = table.Column<int>(type: "int", nullable: true),
                    FKDiaSemana = table.Column<int>(type: "int", nullable: true),
                    FKTipoComida = table.Column<int>(type: "int", nullable: true),
                    FKReceta = table.Column<int>(type: "int", nullable: true),
                    FKIngrediente = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__EntradaP__FB4BC8898F6E638A", x => x.IdEntradaPlan);
                    table.ForeignKey(
                        name: "FK__EntradaPl__FKDia__59063A47",
                        column: x => x.FKDiaSemana,
                        principalTable: "DiaSemanas",
                        principalColumn: "IdDiaSemana");
                    table.ForeignKey(
                        name: "FK__EntradaPl__FKIng__5BE2A6F2",
                        column: x => x.FKIngrediente,
                        principalTable: "Ingredientes",
                        principalColumn: "IdIngredientes");
                    table.ForeignKey(
                        name: "FK__EntradaPl__FKPla__5812160E",
                        column: x => x.FKPlanSemanal,
                        principalTable: "PlanSemanal",
                        principalColumn: "IdPlanSemanal");
                    table.ForeignKey(
                        name: "FK__EntradaPl__FKRec__5AEE82B9",
                        column: x => x.FKReceta,
                        principalTable: "Recetas",
                        principalColumn: "IdReceta");
                    table.ForeignKey(
                        name: "FK__EntradaPl__FKTip__59FA5E80",
                        column: x => x.FKTipoComida,
                        principalTable: "TipoComidas",
                        principalColumn: "IdTipoComida");
                });

            migrationBuilder.CreateTable(
                name: "PasoRecetas",
                columns: table => new
                {
                    IdPasosReceta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdReceta = table.Column<int>(type: "int", nullable: true),
                    Paso = table.Column<int>(type: "int", nullable: true),
                    DescripcionPaso = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PasosRec__3A6D953D75F9A0AA", x => x.IdPasosReceta);
                    table.ForeignKey(
                        name: "FK__PasosRece__FKIdR__45F365D3",
                        column: x => x.FKIdReceta,
                        principalTable: "Recetas",
                        principalColumn: "IdReceta");
                });

            migrationBuilder.CreateTable(
                name: "RecetaIngredientes",
                columns: table => new
                {
                    IdRecetasIngredientes = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdReceta = table.Column<int>(type: "int", nullable: true),
                    FKIdIngrediente = table.Column<int>(type: "int", nullable: true),
                    Cantidad = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    FKIdUnidad = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__RecetasI__45F2873BB933C6DD", x => x.IdRecetasIngredientes);
                    table.ForeignKey(
                        name: "FK__RecetasIn__FKIdI__5070F446",
                        column: x => x.FKIdIngrediente,
                        principalTable: "Ingredientes",
                        principalColumn: "IdIngredientes");
                    table.ForeignKey(
                        name: "FK__RecetasIn__FKIdR__4F7CD00D",
                        column: x => x.FKIdReceta,
                        principalTable: "Recetas",
                        principalColumn: "IdReceta");
                    table.ForeignKey(
                        name: "FK__RecetasIn__FKIdU__5165187F",
                        column: x => x.FKIdUnidad,
                        principalTable: "Unidades",
                        principalColumn: "IdUnidad");
                });

            migrationBuilder.CreateTable(
                name: "RecetaTipoComidas",
                columns: table => new
                {
                    IdRecetaTipoComida = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdReceta = table.Column<int>(type: "int", nullable: false),
                    FKIdTipoComida = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__RecetaTi__B2D0C50C13DFBC27", x => x.IdRecetaTipoComida);
                    table.ForeignKey(
                        name: "FK__RecetaTip__FKIdR__6B24EA82",
                        column: x => x.FKIdReceta,
                        principalTable: "Recetas",
                        principalColumn: "IdReceta");
                    table.ForeignKey(
                        name: "FK__RecetaTip__FKIdT__6C190EBB",
                        column: x => x.FKIdTipoComida,
                        principalTable: "TipoComidas",
                        principalColumn: "IdTipoComida");
                });

            migrationBuilder.CreateTable(
                name: "UsuarioRecetaFavoritas",
                columns: table => new
                {
                    IdUsuarioRecetaFavorita = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FKIdUsuario = table.Column<int>(type: "int", nullable: false),
                    FKIdReceta = table.Column<int>(type: "int", nullable: false),
                    FechaAgregado = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__UsuarioR__DCE6614C9E0F0272", x => x.IdUsuarioRecetaFavorita);
                    table.ForeignKey(
                        name: "FK__UsuarioRe__FKIdR__60A75C0F",
                        column: x => x.FKIdReceta,
                        principalTable: "Recetas",
                        principalColumn: "IdReceta");
                    table.ForeignKey(
                        name: "FK__UsuarioRe__FKIdU__5FB337D6",
                        column: x => x.FKIdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlergenoIngredientes_FKIdAlergeno",
                table: "AlergenoIngredientes",
                column: "FKIdAlergeno");

            migrationBuilder.CreateIndex(
                name: "IX_AlergenoIngredientes_FKIdIngrediente",
                table: "AlergenoIngredientes",
                column: "FKIdIngrediente");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaIngredienteRestricciones_FKIdCategoriaIngrediente",
                table: "CategoriaIngredienteRestricciones",
                column: "FKIdCategoriaIngrediente");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriaIngredienteRestricciones_FKIdRestriccion",
                table: "CategoriaIngredienteRestricciones",
                column: "FKIdRestriccion");

            migrationBuilder.CreateIndex(
                name: "IX_EntradaPlanes_FKDiaSemana",
                table: "EntradaPlanes",
                column: "FKDiaSemana");

            migrationBuilder.CreateIndex(
                name: "IX_EntradaPlanes_FKIngrediente",
                table: "EntradaPlanes",
                column: "FKIngrediente");

            migrationBuilder.CreateIndex(
                name: "IX_EntradaPlanes_FKPlanSemanal",
                table: "EntradaPlanes",
                column: "FKPlanSemanal");

            migrationBuilder.CreateIndex(
                name: "IX_EntradaPlanes_FKReceta",
                table: "EntradaPlanes",
                column: "FKReceta");

            migrationBuilder.CreateIndex(
                name: "IX_EntradaPlanes_FKTipoComida",
                table: "EntradaPlanes",
                column: "FKTipoComida");

            migrationBuilder.CreateIndex(
                name: "IX_IngredienteCategoriaIngredientes_FKIdCategoriaIngrediente",
                table: "IngredienteCategoriaIngredientes",
                column: "FKIdCategoriaIngrediente");

            migrationBuilder.CreateIndex(
                name: "IX_IngredienteCategoriaIngredientes_FKIdIngrediente",
                table: "IngredienteCategoriaIngredientes",
                column: "FKIdIngrediente");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredientes_FKIdCategoriaIngredientes",
                table: "Ingredientes",
                column: "FKIdCategoriaIngredientes");

            migrationBuilder.CreateIndex(
                name: "IX_PasoRecetas_FKIdReceta",
                table: "PasoRecetas",
                column: "FKIdReceta");

            migrationBuilder.CreateIndex(
                name: "IX_PlanSemanal_FKIdUsuario",
                table: "PlanSemanal",
                column: "FKIdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_RecetaIngredientes_FKIdIngrediente",
                table: "RecetaIngredientes",
                column: "FKIdIngrediente");

            migrationBuilder.CreateIndex(
                name: "IX_RecetaIngredientes_FKIdReceta",
                table: "RecetaIngredientes",
                column: "FKIdReceta");

            migrationBuilder.CreateIndex(
                name: "IX_RecetaIngredientes_FKIdUnidad",
                table: "RecetaIngredientes",
                column: "FKIdUnidad");

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_FKIdDificultad",
                table: "Recetas",
                column: "FKIdDificultad");

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_FKIdUsuario",
                table: "Recetas",
                column: "FKIdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_RecetaTipoComidas_FKIdReceta",
                table: "RecetaTipoComidas",
                column: "FKIdReceta");

            migrationBuilder.CreateIndex(
                name: "IX_RecetaTipoComidas_FKIdTipoComida",
                table: "RecetaTipoComidas",
                column: "FKIdTipoComida");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioAlergenos_FKIdAlergeno",
                table: "UsuarioAlergenos",
                column: "FKIdAlergeno");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioAlergenos_FKIdUsuario",
                table: "UsuarioAlergenos",
                column: "FKIdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRecetaFavoritas_FKIdReceta",
                table: "UsuarioRecetaFavoritas",
                column: "FKIdReceta");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRecetaFavoritas_FKIdUsuario",
                table: "UsuarioRecetaFavoritas",
                column: "FKIdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRestricciones_FKIdRestriccion",
                table: "UsuarioRestricciones",
                column: "FKIdRestriccion");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioRestricciones_FKIdUsuario",
                table: "UsuarioRestricciones",
                column: "FKIdUsuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlergenoIngredientes");

            migrationBuilder.DropTable(
                name: "CategoriaIngredienteRestricciones");

            migrationBuilder.DropTable(
                name: "EntradaPlanes");

            migrationBuilder.DropTable(
                name: "IngredienteCategoriaIngredientes");

            migrationBuilder.DropTable(
                name: "PasoRecetas");

            migrationBuilder.DropTable(
                name: "RecetaIngredientes");

            migrationBuilder.DropTable(
                name: "RecetaTipoComidas");

            migrationBuilder.DropTable(
                name: "UsuarioAlergenos");

            migrationBuilder.DropTable(
                name: "UsuarioRecetaFavoritas");

            migrationBuilder.DropTable(
                name: "UsuarioRestricciones");

            migrationBuilder.DropTable(
                name: "DiaSemanas");

            migrationBuilder.DropTable(
                name: "PlanSemanal");

            migrationBuilder.DropTable(
                name: "Ingredientes");

            migrationBuilder.DropTable(
                name: "Unidades");

            migrationBuilder.DropTable(
                name: "TipoComidas");

            migrationBuilder.DropTable(
                name: "Alergenos");

            migrationBuilder.DropTable(
                name: "Recetas");

            migrationBuilder.DropTable(
                name: "Restricciones");

            migrationBuilder.DropTable(
                name: "CategoriaIngredientes");

            migrationBuilder.DropTable(
                name: "Dificultades");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
