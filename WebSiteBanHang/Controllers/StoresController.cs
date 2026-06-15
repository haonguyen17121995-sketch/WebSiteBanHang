using Microsoft.AspNetCore.Mvc;

namespace WebSiteBanHang.Controllers
{
    public class StoresController : Controller
    {
        public IActionResult Index()
        {
            var stores = new List<StoreViewModel>
            {
                new StoreViewModel
                {
                    Name = "Cửa Hàng Tân Mỹ Quận 7",
                    Time = "7H-20H30; T2 - CN",
                    Address = "02 Tân Mỹ, P. Tân Phú, Quận 7, TPHCM",
                    Hotline = "19000098",
                    MapUrl = "https://www.google.com/maps?q=02%20T%C3%A2n%20M%E1%BB%B9%2C%20T%C3%A2n%20Ph%C3%BA%2C%20Qu%E1%BA%ADn%207%2C%20TPHCM&output=embed"
                },
                new StoreViewModel
                {
                    Name = "Cửa Hàng Nguyễn Sỹ Sách, Tân Bình",
                    Time = "7H-20H30; T2 - CN",
                    Address = "A9 Nguyễn Sỹ Sách, P.15, Tân Bình, TPHCM",
                    Hotline = "19000098",
                    MapUrl = "https://www.google.com/maps?q=A9%20Nguy%E1%BB%85n%20S%E1%BB%B9%20S%C3%A1ch%2C%20T%C3%A2n%20B%C3%ACnh%2C%20TPHCM&output=embed"
                },
                new StoreViewModel
                {
                    Name = "Cửa Hàng Phạm Văn Hai, Tân Bình",
                    Time = "7H-20H30; T2 - CN",
                    Address = "15/10 Phạm Văn Hai, P.1, Quận Tân Bình, TPHCM",
                    Hotline = "19000098",
                    MapUrl = "https://www.google.com/maps?q=15%2F10%20Ph%E1%BA%A1m%20V%C4%83n%20Hai%2C%20T%C3%A2n%20B%C3%ACnh%2C%20TPHCM&output=embed"
                },
                new StoreViewModel
                {
                    Name = "[Điểm Bán Hải Sản Sống] Aeon Bình Dương",
                    Time = "9H-22H; T2 - CN",
                    Address = "Số 01 Đại lộ Bình Dương, Khu phố Bình Giao, Thuận An, Bình Dương",
                    Hotline = "19000098",
                    MapUrl = "https://www.google.com/maps?q=Aeon%20B%C3%ACnh%20D%C6%B0%C6%A1ng&output=embed"
                },
                new StoreViewModel
                {
                    Name = "Cửa Hàng Nguyễn Tri Phương, Quận 10",
                    Time = "7H-20H30; T2 - CN",
                    Address = "Quận 10, TPHCM",
                    Hotline = "19000098",
                    MapUrl = "https://www.google.com/maps?q=Qu%E1%BA%ADn%2010%2C%20TPHCM&output=embed"
                }
            };

            return View(stores);
        }
    }

    public class StoreViewModel
    {
        public string Name { get; set; } = string.Empty;

        public string Time { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Hotline { get; set; } = string.Empty;

        public string MapUrl { get; set; } = string.Empty;
    }
}