using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SistemaEscolar.Core.Repositorios.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolar.Repositorios.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Alumno> Alumnos => Set<Alumno>();
        public DbSet<Sexo> Genero => Set<Sexo>();

        public DbSet<Matricula> Matriculas => Set<Matricula>();
        public DbSet<Periodo> Periodos => Set<Periodo>();
        public DbSet<Grado> Grados => Set<Grado>();
        public DbSet<Seccion> Secciones => Set<Seccion>();

        public DbSet<Curso> Cursos => Set<Curso>();

        public DbSet<DocentePeriodo> DocentePeriodos => Set<DocentePeriodo>();

        public DbSet<DetalleMatricula> DetalleMatriculas => Set<DetalleMatricula>();

        public DbSet<ModalidadContrato> ModalidadContratos => Set<ModalidadContrato>();

        public DbSet<Docente> Docentes => Set<Docente>();



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var charToString = new ValueConverter<char, string>(v => v.ToString(), v => string.IsNullOrEmpty(v) ? ' ' : v[0]);

            // Alumno con FKs

            modelBuilder.Entity<Alumno>(e =>
            {
                e.ToTable("Alumno");
                e.HasKey(c => c.IIDALUMNO);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsRequired();
                e.Property(c => c.APPATERNO).HasMaxLength(50).IsRequired();
                e.Property(c => c.APMATERNO).HasMaxLength(50).IsRequired();
                e.Property(c => c.FECHANACIMIENTO).HasColumnType("datetime");
                e.Property(c => c.IIDSEXO);
                e.Property(c => c.TELEFONO).HasMaxLength(15);
                e.Property(c => c.BHABILITADO).HasConversion<int>().HasColumnType("int"); ;

                e.HasOne(p => p.SEXO)
                    .WithMany()
                    .HasForeignKey(p => p.IIDSEXO)
                    .OnDelete(DeleteBehavior.Restrict);



            });


            modelBuilder.Entity<Sexo>(e =>
            {
                e.ToTable("Sexo");
                e.HasKey(x => x.IIDSEXO);
                e.Property(x => x.NOMBRE).IsRequired().HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.HasData(
                    new Sexo { IIDSEXO = 1, NOMBRE = "MASCULINO M" },
                    new Sexo { IIDSEXO = 2, NOMBRE = "FEMENINO F" }
                     );
            });

            modelBuilder.Entity<Matricula>(e =>
            {
                e.ToTable("Matricula");
                e.HasKey(c => c.IDMATRICULA);
                e.Property(c => c.NUMEROMATRICULA).IsRequired();
                e.Property(c => c.NUMEROMATRICULA).HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.Property(c => c.FECHAINICIO).HasColumnType("datetime");
                e.Property(c => c.FECHAFIN).HasColumnType("datetime");

                e.HasOne(p => p.PERIODO)
                 .WithMany()
                 .HasForeignKey(p => p.IDPERIODO)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.GRADO)
              .WithMany()
              .HasForeignKey(p => p.IDGRADO)
              .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.SECCION)
                  .WithMany()
                  .HasForeignKey(p => p.IDSECCION)
                  .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.ALUMNO)
                  .WithMany()
                  .HasForeignKey(p => p.IIDALUMNO)
                  .OnDelete(DeleteBehavior.Restrict);


            });

            modelBuilder.Entity<Periodo>(e =>
            {
                e.ToTable("Periodo");
                e.HasKey(c => c.IDPERIODO);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.HasData(
                  new Periodo { IDPERIODO = 1, NOMBRE = "2025" },
                  new Periodo { IDPERIODO = 2, NOMBRE = "2026" },
                  new Periodo { IDPERIODO = 3, NOMBRE = "2027" }
              );


            });

            modelBuilder.Entity<Grado>(e =>
            {
                e.ToTable("Grado");
                e.HasKey(c => c.IDGRADO);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.HasData(
                  new Grado { IDGRADO = 1, NOMBRE = "PRIMERO" },
                  new Grado { IDGRADO = 2, NOMBRE = "SEGUNDO" },
                  new Grado { IDGRADO = 3, NOMBRE = "TERCERO" }
              );

            });

            modelBuilder.Entity<Seccion>(e =>
            {
                e.ToTable("Seccion");
                e.HasKey(c => c.IDSECCION);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.HasData(
                  new Seccion { IDSECCION = 1, NOMBRE = "A" },
                  new Seccion { IDSECCION = 2, NOMBRE = "B" },
                  new Seccion { IDSECCION = 3, NOMBRE = "C" }
              );
            });
            modelBuilder.Entity<Curso>(e =>
            {
                e.ToTable("Curso");
                e.HasKey(c => c.IDCURSO);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.Property(c => c.DESCRIPCION).HasMaxLength(200).IsUnicode(false).HasColumnType("varchar(200)");
                e.HasData(
                   new Curso { IDCURSO = 1, NOMBRE = "MATEMATICAS", DESCRIPCION = "CURSO DE MATEMATICAS BASICAS" },
                   new Curso { IDCURSO = 2, NOMBRE = "LENGUAJE", DESCRIPCION = "CURSO DE LENGUAJE Y COMUNICACION" },
                   new Curso { IDCURSO = 3, NOMBRE = "CIENCIAS", DESCRIPCION = "CURSO DE CIENCIAS NATURALES" }

               );
            });

            modelBuilder.Entity<ModalidadContrato>(e =>
            {
                e.ToTable("ModalidadContrato");
                e.HasKey(x => x.IDMODALIDADCONTRATO);
                e.Property(x => x.NOMBRE).IsRequired().HasMaxLength(50).IsUnicode(false).HasColumnType("varchar(50)");
                e.Property(x => x.DESCRIPCION).IsRequired().HasMaxLength(200).IsUnicode(false).HasColumnType("varchar(200)");
                e.HasData(
                    new ModalidadContrato { IDMODALIDADCONTRATO = 1, NOMBRE = "TIEMPO COMPLETO", DESCRIPCION = "JORNADA DE 8 HORAS DIARIAS" },
                    new ModalidadContrato { IDMODALIDADCONTRATO = 2, NOMBRE = "MEDIO TIEMPO", DESCRIPCION = "JORNADA DE 4 HORAS DIARIAS" },
                    new ModalidadContrato { IDMODALIDADCONTRATO = 3, NOMBRE = "POR HORAS", DESCRIPCION = "JORNADA SEGUN ACUERDO" },
                    new ModalidadContrato { IDMODALIDADCONTRATO = 4, NOMBRE = "CONTRATO FIJO", DESCRIPCION = "CONTRATO POR TIEMPO FIJO" },
                    new ModalidadContrato { IDMODALIDADCONTRATO = 5, NOMBRE = "CONTRATO INDEFINIDO", DESCRIPCION = "CONTRATO POR TIEMPO INDEFINIDO" },
                    new ModalidadContrato { IDMODALIDADCONTRATO = 6, NOMBRE = "PRACTICAS PROFESIONALES", DESCRIPCION = "CONTRATO PARA PRACTICAS PROFESIONALES" }




                     );


            });

            modelBuilder.Entity<DocentePeriodo>(e =>
            {
                e.ToTable("DocentePeriodo");
                e.HasKey(c => c.IDDOCENTEPERIODO);
                e.HasOne(p => p.DOCENTE)
                 .WithMany()
                 .HasForeignKey(p => p.IDDOCENTE)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.PERIODO)
              .WithMany()
              .HasForeignKey(p => p.IDPERIODO)
              .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<DetalleMatricula>(e =>
            {
                e.ToTable("DetalleMatricula");
                e.HasKey(c => c.IDDETALLEMATRICULA);
                e.Property(p => p.NOTA1).HasColumnType("decimal(5,2)").HasPrecision(5, 2);
                e.Property(p => p.NOTA2).HasColumnType("decimal(5,2)").HasPrecision(5, 2);
                e.Property(p => p.NOTA3).HasColumnType("decimal(5,2)").HasPrecision(5, 2);
                e.Property(p => p.NOTA4).HasColumnType("decimal(5,2)").HasPrecision(5, 2);
                e.Property(p => p.PROMEDIO).HasColumnType("decimal(5,2)").HasPrecision(5, 2);

                e.HasOne(p => p.MATRICULA)
                  .WithMany()
                  .HasForeignKey(p => p.IDMATRICULA)
                  .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(p => p.CURSOS)
                    .WithMany()
                    .HasForeignKey(p => p.IDCURSO)
                    .OnDelete(DeleteBehavior.Restrict);




            });

            modelBuilder.Entity<Docente>(e =>
            {
                e.ToTable("Docente");
                e.HasKey(c => c.IDDOCENTE);
                e.Property(c => c.NOMBRE).HasMaxLength(50).IsRequired();
                e.Property(c => c.APPATERNO).HasMaxLength(50).IsRequired();
                e.Property(c => c.APMATERNO).HasMaxLength(50).IsRequired();
                e.Property(c => c.DIRECCION).HasMaxLength(15);
                e.Property(c => c.TELEFONOCELULAR).HasMaxLength(15);
                e.Property(c => c.TELEFONOFIJO).HasMaxLength(15);
                e.Property(c => c.EMAIL).HasMaxLength(100);
                e.Property(c => c.FECHACONTRATO).HasColumnType("datetime");
                e.Property(p => p.BMODALIDAD).HasConversion<int>().HasColumnType("int");

                e.HasOne(p => p.MODALIDADCONTRATO)
                    .WithMany()
                    .HasForeignKey(p => p.IDMODALIDADCONTRATO)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.SEXO)
                    .WithMany()
                    .HasForeignKey(p => p.IIDSEXO)
                    .OnDelete(DeleteBehavior.Restrict);

            });








        }
    }
}
