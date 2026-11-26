using System;
using System.Collections.Generic;
using System.Text;

namespace YMH219_NotepadApp
{
    public class Not
    {
        public string Baslik { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        // ListBox bir nesneyi ekranda gösterirken bu metodu çağırır.
        // Bunu yazmazsak listede "YMH219_NotepadApp.Not" gibi anlamsız bir yazı görünür.
        public override string ToString()
        {
            return Baslik;
        }
    }
}
