using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQLite.Clases
{

    [Table ("Cliente")]
    public class Cliente
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Column("Nombres"), NotNull]
        public string Nombres { get; set; }

        [Column("Apellidos"), NotNull]
        public string Apellidos { get; set; }

        [Column("Direccion"), MaxLength(100), NotNull]
        public string Direccion { get; set; }

        [Column("Telefono"), Unique, NotNull]
        public string Telefono { get; set; }

        [Column("Email"), Unique, NotNull]
        public string Email { get; set; }

        [Ignore]
        public int Edad { get; set; }

    }
}
