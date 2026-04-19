using Microsoft.AspNetCore.Mvc;
using System.Data.OleDb;

namespace Rezervasiya.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult RezervEt(string OtaqNo, DateTime Tarix, string Saat)
        {
            //  Keçmiş tarix olmaz
            if (Tarix.Date < DateTime.Now.Date)
            {
                TempData["Mesaj"] = "Səhv: Keçmiş tarixə rezervasiya etmək olmaz!";
                return RedirectToAction("Index");
            }

            // Access yolu 
            string yol = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user1\Documents\Database2.accdb";

            using (OleDbConnection baglanti = new OleDbConnection(yol))
            {
                try
                {
                    baglanti.Open();
                    // Table1 adını bura yazdım
                    string sql = "INSERT INTO Table1 (OtaqNo, [Tarix], [Saat]) VALUES (@o, @t, @s)";
                    using (OleDbCommand komand = new OleDbCommand(sql, baglanti))
                    {
                        komand.Parameters.AddWithValue("@o", OtaqNo ?? "Otaq 402");
                        komand.Parameters.AddWithValue("@t", Tarix.ToShortDateString());
                        komand.Parameters.AddWithValue("@s", Saat ?? "09:00");
                        komand.ExecuteNonQuery();
                    }
                    TempData["Mesaj"] = "Uğurla rezervasiya edildi!";
                }
                catch (System.Exception ex)
                {
                    TempData["Mesaj"] = "Baza xətası: " + ex.Message;
                }
            }
            return RedirectToAction("Index");
        }
    }
}