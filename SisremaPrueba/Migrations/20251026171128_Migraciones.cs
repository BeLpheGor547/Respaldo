using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SisremaPrueba.Migrations
{
    /// <inheritdoc />
    public partial class Migraciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Curso",
                columns: table => new
                {
                    IDCURSO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    DESCRIPCION = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Curso", x => x.IDCURSO);
                });

            migrationBuilder.CreateTable(
                name: "Grado",
                columns: table => new
                {
                    IDGRADO = table.Column<byte>(type: "tinyint", nullable: false),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grado", x => x.IDGRADO);
                });

            migrationBuilder.CreateTable(
                name: "ModalidadContrato",
                columns: table => new
                {
                    IDMODALIDADCONTRATO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    DESCRIPCION = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModalidadContrato", x => x.IDMODALIDADCONTRATO);
                });

            migrationBuilder.CreateTable(
                name: "Periodo",
                columns: table => new
                {
                    IDPERIODO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Periodo", x => x.IDPERIODO);
                });

            migrationBuilder.CreateTable(
                name: "Seccion",
                columns: table => new
                {
                    IDSECCION = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seccion", x => x.IDSECCION);
                });

            migrationBuilder.CreateTable(
                name: "Sexo",
                columns: table => new
                {
                    IIDSEXO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sexo", x => x.IIDSEXO);
                });

            migrationBuilder.CreateTable(
                name: "Alumno",
                columns: table => new
                {
                    IIDALUMNO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    APPATERNO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    APMATERNO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FECHANACIMIENTO = table.Column<DateTime>(type: "datetime", nullable: false),
                    IIDSEXO = table.Column<int>(type: "int", nullable: false),
                    TELEFONO = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    CONTRASEÑA = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BHABILITADO = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alumno", x => x.IIDALUMNO);
                    table.ForeignKey(
                        name: "FK_Alumno_Sexo_IIDSEXO",
                        column: x => x.IIDSEXO,
                        principalTable: "Sexo",
                        principalColumn: "IIDSEXO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Docente",
                columns: table => new
                {
                    IDDOCENTE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    APPATERNO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    APMATERNO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IIDSEXO = table.Column<int>(type: "int", nullable: false),
                    DIRECCION = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    TELEFONOCELULAR = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    TELEFONOFIJO = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    EMAIL = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FECHACONTRATO = table.Column<DateTime>(type: "datetime", nullable: true),
                    IDMODALIDADCONTRATO = table.Column<int>(type: "int", nullable: false),
                    BMODALIDAD = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Docente", x => x.IDDOCENTE);
                    table.ForeignKey(
                        name: "FK_Docente_ModalidadContrato_IDMODALIDADCONTRATO",
                        column: x => x.IDMODALIDADCONTRATO,
                        principalTable: "ModalidadContrato",
                        principalColumn: "IDMODALIDADCONTRATO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Docente_Sexo_IIDSEXO",
                        column: x => x.IIDSEXO,
                        principalTable: "Sexo",
                        principalColumn: "IIDSEXO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Matricula",
                columns: table => new
                {
                    IDMATRICULA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NUMEROMATRICULA = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    IDPERIODO = table.Column<int>(type: "int", nullable: false),
                    FECHAINICIO = table.Column<DateTime>(type: "datetime", nullable: true),
                    FECHAFIN = table.Column<DateTime>(type: "datetime", nullable: true),
                    IDGRADO = table.Column<byte>(type: "tinyint", nullable: false),
                    IDSECCION = table.Column<int>(type: "int", nullable: false),
                    IIDALUMNO = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matricula", x => x.IDMATRICULA);
                    table.ForeignKey(
                        name: "FK_Matricula_Alumno_IIDALUMNO",
                        column: x => x.IIDALUMNO,
                        principalTable: "Alumno",
                        principalColumn: "IIDALUMNO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matricula_Grado_IDGRADO",
                        column: x => x.IDGRADO,
                        principalTable: "Grado",
                        principalColumn: "IDGRADO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matricula_Periodo_IDPERIODO",
                        column: x => x.IDPERIODO,
                        principalTable: "Periodo",
                        principalColumn: "IDPERIODO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Matricula_Seccion_IDSECCION",
                        column: x => x.IDSECCION,
                        principalTable: "Seccion",
                        principalColumn: "IDSECCION",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DocentePeriodo",
                columns: table => new
                {
                    IDDOCENTEPERIODO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDDOCENTE = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    IDPERIODO = table.Column<int>(type: "int", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocentePeriodo", x => x.IDDOCENTEPERIODO);
                    table.ForeignKey(
                        name: "FK_DocentePeriodo_Docente_IDDOCENTE",
                        column: x => x.IDDOCENTE,
                        principalTable: "Docente",
                        principalColumn: "IDDOCENTE",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocentePeriodo_Periodo_IDPERIODO",
                        column: x => x.IDPERIODO,
                        principalTable: "Periodo",
                        principalColumn: "IDPERIODO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleMatricula",
                columns: table => new
                {
                    IDDETALLEMATRICULA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDMATRICULA = table.Column<int>(type: "int", nullable: false),
                    IDCURSO = table.Column<int>(type: "int", nullable: false),
                    NOTA1 = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    NOTA2 = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    NOTA3 = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    NOTA4 = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    PROMEDIO = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleMatricula", x => x.IDDETALLEMATRICULA);
                    table.ForeignKey(
                        name: "FK_DetalleMatricula_Curso_IDCURSO",
                        column: x => x.IDCURSO,
                        principalTable: "Curso",
                        principalColumn: "IDCURSO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetalleMatricula_Matricula_IDMATRICULA",
                        column: x => x.IDMATRICULA,
                        principalTable: "Matricula",
                        principalColumn: "IDMATRICULA",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Curso",
                columns: new[] { "IDCURSO", "DESCRIPCION", "NOMBRE" },
                values: new object[,]
                {
                    { 1, "CURSO DE MATEMATICAS BASICAS", "MATEMATICAS" },
                    { 2, "CURSO DE LENGUAJE Y COMUNICACION", "LENGUAJE" },
                    { 3, "CURSO DE CIENCIAS NATURALES", "CIENCIAS" }
                });

            migrationBuilder.InsertData(
                table: "Grado",
                columns: new[] { "IDGRADO", "NOMBRE" },
                values: new object[,]
                {
                    { (byte)1, "PRIMERO" },
                    { (byte)2, "SEGUNDO" },
                    { (byte)3, "TERCERO" }
                });

            migrationBuilder.InsertData(
                table: "ModalidadContrato",
                columns: new[] { "IDMODALIDADCONTRATO", "DESCRIPCION", "NOMBRE" },
                values: new object[,]
                {
                    { 1, "JORNADA DE 8 HORAS DIARIAS", "TIEMPO COMPLETO" },
                    { 2, "JORNADA DE 4 HORAS DIARIAS", "MEDIO TIEMPO" },
                    { 3, "JORNADA SEGUN ACUERDO", "POR HORAS" },
                    { 4, "CONTRATO POR TIEMPO FIJO", "CONTRATO FIJO" },
                    { 5, "CONTRATO POR TIEMPO INDEFINIDO", "CONTRATO INDEFINIDO" },
                    { 6, "CONTRATO PARA PRACTICAS PROFESIONALES", "PRACTICAS PROFESIONALES" }
                });

            migrationBuilder.InsertData(
                table: "Periodo",
                columns: new[] { "IDPERIODO", "NOMBRE" },
                values: new object[,]
                {
                    { 1, "2025" },
                    { 2, "2026" },
                    { 3, "2027" }
                });

            migrationBuilder.InsertData(
                table: "Seccion",
                columns: new[] { "IDSECCION", "NOMBRE" },
                values: new object[,]
                {
                    { 1, "A" },
                    { 2, "B" },
                    { 3, "C" }
                });

            migrationBuilder.InsertData(
                table: "Sexo",
                columns: new[] { "IIDSEXO", "NOMBRE" },
                values: new object[,]
                {
                    { 1, "MASCULINO M" },
                    { 2, "FEMENINO F" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alumno_IIDSEXO",
                table: "Alumno",
                column: "IIDSEXO");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleMatricula_IDCURSO",
                table: "DetalleMatricula",
                column: "IDCURSO");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleMatricula_IDMATRICULA",
                table: "DetalleMatricula",
                column: "IDMATRICULA");

            migrationBuilder.CreateIndex(
                name: "IX_Docente_IDMODALIDADCONTRATO",
                table: "Docente",
                column: "IDMODALIDADCONTRATO");

            migrationBuilder.CreateIndex(
                name: "IX_Docente_IIDSEXO",
                table: "Docente",
                column: "IIDSEXO");

            migrationBuilder.CreateIndex(
                name: "IX_DocentePeriodo_IDDOCENTE",
                table: "DocentePeriodo",
                column: "IDDOCENTE");

            migrationBuilder.CreateIndex(
                name: "IX_DocentePeriodo_IDPERIODO",
                table: "DocentePeriodo",
                column: "IDPERIODO");

            migrationBuilder.CreateIndex(
                name: "IX_Matricula_IDGRADO",
                table: "Matricula",
                column: "IDGRADO");

            migrationBuilder.CreateIndex(
                name: "IX_Matricula_IDPERIODO",
                table: "Matricula",
                column: "IDPERIODO");

            migrationBuilder.CreateIndex(
                name: "IX_Matricula_IDSECCION",
                table: "Matricula",
                column: "IDSECCION");

            migrationBuilder.CreateIndex(
                name: "IX_Matricula_IIDALUMNO",
                table: "Matricula",
                column: "IIDALUMNO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetalleMatricula");

            migrationBuilder.DropTable(
                name: "DocentePeriodo");

            migrationBuilder.DropTable(
                name: "Curso");

            migrationBuilder.DropTable(
                name: "Matricula");

            migrationBuilder.DropTable(
                name: "Docente");

            migrationBuilder.DropTable(
                name: "Alumno");

            migrationBuilder.DropTable(
                name: "Grado");

            migrationBuilder.DropTable(
                name: "Periodo");

            migrationBuilder.DropTable(
                name: "Seccion");

            migrationBuilder.DropTable(
                name: "ModalidadContrato");

            migrationBuilder.DropTable(
                name: "Sexo");
        }
    }
}
