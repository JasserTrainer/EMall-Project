using _2_EMall_Project.DTO;
using _2_EMall_Project.DTO.Offer;
using _2_EMall_Project.DTO.Services;
using _2_EMall_Project.Models;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace _2_EMall_Project.Controllers
{
    public class HomeController : Controller
    {

        private readonly EMallContext _Context;
        public HomeController(EMallContext StoresContext)
        {
            _Context = StoresContext;
        }
        #region User_Site
        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if(userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            ViewBag.Category = _Context.Categories.ToList();
            return View(Tuple.Create(_Context.Categories.ToList(), _Context.PannerImages.ToList()));
        }
        public IActionResult Search(string searcho)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            ViewBag.Category = _Context.Categories.ToList();
            if (searcho != null)
            {
                ViewBag.Title = "Search Result";
                int skipAmount = 20 * 1 - (20);
                var products = _Context.Products.Where(x => x.Name.Contains(searcho)
                || x.Name.StartsWith(searcho) || x.Name.EndsWith(searcho)).Skip(skipAmount).Take(20).ToList();

                var Stores = _Context.Stores.Where(x => x.Name.Contains(searcho)
                || x.Name.StartsWith(searcho) || x.Name.EndsWith(searcho)).Skip(skipAmount).Take(20).ToList();
                var barands = _Context.Brands.Where(x => x.Name.Contains(searcho)
               || x.Name.StartsWith(searcho) || x.Name.EndsWith(searcho)).Skip(skipAmount).Take(20).ToList();
                ViewBag.PagesCount = (products.Count() + Stores.Count() + barands.Count()) / 20;
                return View(Tuple.Create(products, Stores, barands));

            }
            return RedirectToAction("Index");
        }
        public  IActionResult Stores(int? categoryId, int pageSize = 10, int pageNumber = 1)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            ViewBag.Category = _Context.Categories.ToList();
            ViewBag.Title = "Stores";
            ViewBag.TId = 0;
            if (categoryId != null)
            {
                int skipAmount2 = pageSize * pageNumber - (pageSize);
                var catgories = _Context.Categories.ToList();
                var stores = _Context.Stores.Where(x => x.CategoryId == categoryId).Skip(skipAmount2).Take(pageSize);
                ViewBag.PagesCount = _Context.Stores.Where(x => x.CategoryId == categoryId).Count() / 10;
                var innerJointemp = from c in catgories
                                    join s in stores
                                    on c.CategoryId equals s.CategoryId
                                    select new GeneralDTORes
                                    {
                                        StoreId = s.StoreId,
                                        Name = s.Name,
                                        Description = s.Description,
                                        ImagePath = s.ImagePath,
                                        Category = c.Name,
                                        CategoryId = c.CategoryId
                                    };
                ViewBag.Title = _Context.Categories.Where(x => x.CategoryId == categoryId).Single().Name;
                ViewBag.TId = 100;
                return View(innerJointemp);
            }

            int skipAmount = pageSize * pageNumber - (pageSize);
            var Stores = _Context.Stores.Skip(skipAmount).Take(pageSize);
            ViewBag.PagesCount = _Context.Stores.Count() / 10;
            var categories = _Context.Categories;
            var innerJoin = from c in categories
                            join s in Stores
                            on c.CategoryId equals s.CategoryId
                            select new GeneralDTORes
                            {
                                StoreId = s.StoreId,
                                Name = s.Name,
                                Description = s.Description,
                                ImagePath = s.ImagePath,
                                Category = c.Name,
                                CategoryId = c.CategoryId
                            };
            return View(innerJoin);
        }
        public IActionResult Products(int? storeId, int pageSize = 10, int pageNumber = 1)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            ViewBag.Title = "Products";
            ViewBag.Category = _Context.Categories.ToList();
            ViewBag.TId = 0;
            if (storeId != null)
            {
                
                int skipAmount2 = pageSize * pageNumber - (pageSize);
                var stores = _Context.Stores.Where(x => x.StoreId == storeId).ToList();
                var product = _Context.Products.Where(x => x.StoreId == storeId).Skip(skipAmount2).Take(pageSize).ToList();
                ViewBag.PagesCount = _Context.Products.Where(x => x.StoreId == storeId).Count() / 10;
                var innerJointemp = from p in product
                                    join s in stores
                                    on p.StoreId equals s.StoreId
                                    select new GeneralDTORes
                                    {
                                        ProductId = p.ProductId,
                                        StoreId = s.StoreId,
                                        Name = p.Name,
                                        Description = p.Description,
                                        ImagePath = p.ImagePath,
                                        Price = p.Price.ToString()
                                    };
                if (innerJointemp.Count() > 0)
                {
					ViewBag.Title = stores.ElementAt(0).Name + "  Products";
				}
                ViewBag.Title ="Products";
                ViewBag.TId = 100;
                return View(innerJointemp);
            }

            int skipAmount = pageSize * pageNumber - (pageSize);
            var products = _Context.Products.Skip(skipAmount).Take(pageSize).ToList();
            ViewBag.PagesCount = _Context.Products.Count() / 10;
            var Stores = _Context.Stores.ToList();
            var innerJoin = from p in products
                            join s in Stores
                            on p.StoreId equals s.StoreId
                            select new GeneralDTORes
                            {
                                ProductId = p.ProductId,
                                StoreId = s.StoreId,
                                Name = p.Name,
                                Description = p.Description,
                                ImagePath = p.ImagePath,
                                Price = p.Price.ToString()
                            };
            return View(innerJoin);
        }

        public IActionResult Offer(int pageSize = 10, int pageNumber = 1)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            ViewBag.Title = "Offer";
            ViewBag.Category = _Context.Categories.ToList();
            int skipAmount = pageSize * pageNumber - (pageSize);
            var products = _Context.Products.Where(y => y.IsHaveOffer == true && y.EndDate > DateTime.Now).Skip(skipAmount).Take(pageSize).ToList();
            ViewBag.PagesCount = _Context.Products.Where(y => y.IsHaveOffer == true && y.EndDate > DateTime.Now).Count() / 10;
            var Stores = _Context.Stores.ToList();
            var innerJoin = from p in products
                            join s in Stores
                            on p.StoreId equals s.StoreId
                            select new OfferDTORes
                            {
                                ProductId=p.ProductId, 
                                StoreId=s.StoreId,
                                Name = p.Name,
                                Description = p.Description,
                                ImagePath = p.ImagePath,
                                Store = s.Name,
                                Price = p.Price.ToString(),
                                PriceNew = ((float)p.Price - ((float)p.Price * ((float)p.DiscountPercent) / 100)).ToString().Replace(",", "."),
                                EndDate = p.EndDate.ToString()

                            };

            return View(innerJoin);
        }
        public IActionResult Brands(int pageSize = 10, int pageNumber = 1)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            ViewBag.Title = "Brands";
            ViewBag.Category = _Context.Categories.ToList();
            int skipAmount = pageSize * pageNumber - (pageSize);
            var brands = _Context.Brands.Skip(skipAmount).Take(pageSize).ToList();
            ViewBag.PagesCount = _Context.Brands.Count() / 10;

            return View(brands);
        }

        public IActionResult PreviousOrder()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            ViewBag.Category = _Context.Categories.ToList();
            if (userId != 0 && userTypeId =="User")
            {
                var users = _Context.Users.Where(user => user.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
                var carts = _Context.Carts.Where(cart => cart.UserId == HttpContext.Session.GetInt32("UserId") && cart.IsActive == false).ToList();
                var orders = _Context.Orders.ToList();

                var myRecentOrder = from u in users
                                    join
                                    c in carts on u.UserId equals c.UserId
                                    join o in orders on c.CartId equals o.CartId
                                    select new OrderDetails
                                    {
                                        User = u,
                                        Cart = c,
                                        Order = o
                                    };

                return View(myRecentOrder);
            }
            else
            {
                return RedirectToAction("Login");
            }
        }
        public IActionResult OrderDetails(int cartId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            ViewBag.Category = _Context.Categories.ToList();
            if (userId != 0 && userTypeId =="User")
            {
                var users = _Context.Users.Where(user => user.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
                var carts = _Context.Carts.Where(cart => cart.CartId == cartId && cart.IsActive == false).ToList();
                var product = _Context.CartItems.Where(item => item.CartId == cartId).ToList();
                var item = _Context.Products.ToList();
                var stores=_Context.Stores.ToList();

                var innerJoin = from u in users
                                join c in carts
                                on u.UserId equals c.UserId
                                join p in product
                                on c.CartId equals p.CartId
                                join i in item
                                on p.ItemId equals i.ProductId
                                join s in stores
                                on i.StoreId equals s.StoreId

                                select new CartItems
                                {
                                    users = u,
                                    cart = c,
                                    items = p,
                                    Products = i,
                                    Store=s
                                };
                return View(innerJoin);
            }
            else
            {
                return RedirectToAction("Login");
            }
        }
        public IActionResult Cart()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            ViewBag.Category = _Context.Categories.ToList();
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            if (userId != 0 && userTypeId =="User")
            {
               
               
                var users = _Context.Users.Where(user => user.UserId == HttpContext.Session.GetInt32("UserId")).ToList();
                var carts = _Context.Carts.Where(cart => cart.UserId == HttpContext.Session.GetInt32("UserId") && cart.IsActive == true).ToList();
                var product = _Context.CartItems.Where(item => item.CartId == HttpContext.Session.GetInt32("CartId")).ToList();
                var item = _Context.Products.ToList();
                var stores = _Context.Stores.ToList();
                var innerJoin = from u in users
                                join c in carts
                                on u.UserId equals c.UserId
                                join p in product
                                on c.CartId equals p.CartId
                                join i in item
                                on p.ItemId equals i.ProductId
                                join s in stores
                                on i.StoreId equals s.StoreId

                                select new CartItems
                                {
                                    users = u,
                                    cart = c,
                                    items = p,
                                    Products = i,
                                    Store = s
                                };
                return View(innerJoin);
            }
            else
            {
                return RedirectToAction("Login");
            }
        }
        #endregion

        #region UserActions
        public IActionResult AddToMyCart(int productId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            if (userId != 0 && userTypeId =="User")
            {
                var cart = _Context.Carts
                           .Where(x => x.UserId == userId && x.IsActive == true).SingleOrDefault();
                if (cart == null)
                {
                    Cart cart1 = new Cart();
                    cart1.IsActive = true;
                    cart1.UserId = userId;
                    _Context.Add(cart1);
                    _Context.SaveChanges();
                    HttpContext.Session.SetInt32("CartId", cart1.CartId);
                }
                else
                {
                    HttpContext.Session.SetInt32("CartId", cart.CartId);
                }

                var cartItem = _Context.CartItems.Where(item =>
                     item.CartId == HttpContext.Session.GetInt32("CartId") && item.CartItemId == productId).FirstOrDefault();

                var product = _Context.Products.Where(i => i.ProductId == productId).SingleOrDefault();
                if (product != null)
                {
                    if (cartItem == null)
                    {
                        if (product.Qtn >= 1)
                        {
                            CartItem cartItemNew = new CartItem();
                            cartItemNew.CartItemId = _Context.CartItems.OrderByDescending(x => x.CartItemId).FirstOrDefault().CartItemId + 1;
                            cartItemNew.CartId = HttpContext.Session.GetInt32("CartId");
                            cartItemNew.ItemId = productId;
                            cartItemNew.Quantity = 1;
                            cartItemNew.NetAmount = product.IsHaveOffer == true && product.EndDate>System.DateTime.Now ? product.OfferPrice:product.Price;
                            _Context.Add(cartItemNew);
                            _Context.SaveChanges();

                            product.Qtn -= 1;
                            _Context.Products.Update(product);
                            _Context.SaveChanges();
                        }

                    }
                    else
                    {
                        if (product.Qtn >= 1)
                        {
                            cartItem.Quantity = ++cartItem.Quantity;
                            cartItem.NetAmount += product.IsHaveOffer == true && product.EndDate > System.DateTime.Now ? product.OfferPrice : product.Price;
                            _Context.Update(cartItem);
                            _Context.SaveChanges();
                            product.Qtn -= 1;
                            _Context.Products.Update(product);
                            _Context.SaveChanges();
                        }
                    }
                }

                return RedirectToAction("Cart");
            }
            else
            {
                return RedirectToAction("Login");
            }

        }
        public IActionResult RemoveFromMyCart(int productId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            var bouns = _Context.CartItems.Where(x => x.ItemId == productId && x.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
            if (bouns != null)
            {
                if (bouns.Quantity == 1)
                {
                    _Context.Remove(bouns);
                    _Context.SaveChanges();
                }
                else
                {
                    bouns.NetAmount -= (bouns.NetAmount / bouns.Quantity);
                    bouns.Quantity = --bouns.Quantity;
                    _Context.Update(bouns);
                    _Context.SaveChanges();
                }

            }

            _Context.SaveChanges();
            return RedirectToAction("Cart");
        }
        public IActionResult DeleteCartItem(int cartItemId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            if (userId != 0 && userTypeId =="User")
            {
                var bouns = _Context.CartItems.Where(x => x.CartItemId == cartItemId && x.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
                if (bouns != null)
                {
                    _Context.Remove(bouns);
                    _Context.SaveChanges();
                }

                _Context.SaveChanges();
                return RedirectToAction("Cart");
            }
            else
            {
                return RedirectToAction("Login");
            }


        }
        public IActionResult CheckoutOrder()
        {
            ViewBag.Category = _Context.Categories.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult CheckoutOrder(string title, string note)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            if (userId != 0 && userTypeId =="User")
            {
                Order order = new Order();
                order.Title = title;
                order.Notes = note;
                order.TotalPrice = _Context.CartItems.Where(cart => cart.CartId == HttpContext.Session.GetInt32("CartId"))
                    .Sum(n => n.NetAmount);
                order.IsCompleted = false;
                order.CartId = HttpContext.Session.GetInt32("CartId");
                order.SubmitedDate = System.DateTime.Now;
                var carts = _Context.Carts.Where(cart => cart.CartId == HttpContext.Session.GetInt32("CartId")).SingleOrDefault();
                carts.IsActive = false;
                _Context.Update(carts);
                _Context.Add(order);
                _Context.SaveChanges();

                return RedirectToAction("Index");
            }
            else
            {
                return RedirectToAction("Login");
            }
        }
		#endregion

		#region Authantication
		public IActionResult Register()
		{
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> Register(string email, string password, string phone
			, string name, string visa, string cvv2, DateTime date)
		{
			User register = new User();
			register.Email = email;
			register.Password = password;
			register.Phone = phone;
			register.Name = name;
			register.Username = email;
			register.IsLoggedIn = false;
			register.Date = date;
			register.VisaNumber = visa;
			register.Cvv2 = cvv2;
			register.IsAdmin = false;
			_Context.Add(register);
			_Context.SaveChanges();
			return RedirectToAction("Login");
		}
		public IActionResult Login()
		{
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> Login(string email, string password)
		{
			var login = await _Context.Users.Where(e => e.Username == email
			&& e.Password == password).FirstOrDefaultAsync();
			if (login != null)
			{
				HttpContext.Session.SetInt32("UserId", login.UserId);
				HttpContext.Session.SetString("Role", login.IsAdmin == false ? "User" : "Admin");
				login.IsLoggedIn = true;
				_Context.Update(login);
				await _Context.SaveChangesAsync();
				if (login.IsAdmin == false)
				{
					var cart = _Context.Carts
						   .Where(x => x.UserId == login.UserId && x.IsActive == true).SingleOrDefault();
					if (cart == null)
					{
						Cart cart1 = new Cart();
						cart1.IsActive = true;
						cart1.UserId = login.UserId;
						_Context.Add(cart1);
						_Context.SaveChanges();
						HttpContext.Session.SetInt32("CartId", cart1.CartId);
					}
					else
					{
						HttpContext.Session.SetInt32("CartId", cart.CartId);
					}


					return RedirectToAction("Index");
				}
				else
				{
					return RedirectToAction("ManageStores");
				}
			}
			return RedirectToAction("Index");
			//return View();
		}

		public async Task<IActionResult> Logout()
		{
			int? urname = HttpContext.Session.GetInt32("UserId");
			if (urname == null)
			{
				HttpContext.Session.Remove("UserId");
				HttpContext.Session.Remove("Role");
				HttpContext.Session.Clear();
				ViewBag.Layout = "Gest";
				return RedirectToAction("Index");
			}
			else
			{
				var login = _Context.Users.Where(e => e.UserId == urname && e.IsLoggedIn == true).FirstOrDefault();
				if (login != null)
				{
					login.IsLoggedIn = false;
					_Context.Update(login);
					await _Context.SaveChangesAsync();
					HttpContext.Session.Remove("UserId");
					HttpContext.Session.Remove("Role");
					HttpContext.Session.Clear();
					return RedirectToAction("Index");
				}
				return RedirectToAction("Index");
			}
		}
		#endregion


        //***********************Admin************************
		#region Stores
		public async Task<IActionResult> ManageStores()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
                string? urname = HttpContext.Session.GetString("UserId");
                if (urname == null)
                {
                    return RedirectToAction("Index");
                }
                ViewBag.types = _Context.Categories.ToList();
                return View(_Context.Stores);
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            return RedirectToAction("Index");
        }
        public IActionResult CreateStores()
        {
			ViewBag.types = _Context.Categories.ToList();
			return View();
        }
		[HttpPost]
        public async Task<IActionResult> CreateStores(string name, string desc, int categoryId, IFormFile image)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            string s = "";
            using (var ms = new MemoryStream())
            {
                await image.CopyToAsync(ms);
                var fileBytes = ms.ToArray();
                s = Convert.ToBase64String(fileBytes);
                Store Stores = new Store();
                Stores.Name = name;
                Stores.Description = desc;
                Stores.ImagePath = "data:image / png; base64," + s;
                Stores.CategoryId = categoryId;
                await _Context.AddAsync(Stores);
                await _Context.SaveChangesAsync();
                return RedirectToAction("ManageStores");
            }

        }
        public async Task<IActionResult> UpdateStores(int Id)
        {
            ViewBag.types = _Context.Categories.ToList();
            var service = await _Context.Stores.FirstOrDefaultAsync(x => x.StoreId == Id);
            if (service == null)
            {
                return RedirectToAction("ManageStores");
            }
            else
            {
                return View(service);
            }

        }
        [HttpPost]
        public async Task<IActionResult> UpdateStores(int Id, string name, string desc, IFormFile image)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                var service = await _Context.Stores.FirstOrDefaultAsync(x => x.StoreId == Id);
                if (service != null)
                {
                    if (image == null)
                    {
                        service.Name = name;
                        service.Description = desc;
                        _Context.Update(service);
                        _Context.SaveChanges();
                        return RedirectToAction("ManageStores");
                    }
                    else
                    {
                        string s = "";
                        using (var ms = new MemoryStream())
                        {
                            await image.CopyToAsync(ms);
                            var fileBytes = ms.ToArray();
                            s = Convert.ToBase64String(fileBytes);
                            service.Name = name;
                            service.Description = desc;
                            service.ImagePath = "data:image / png; base64," + s;
                            _Context.Update(service);
                            _Context.SaveChanges();
                            return RedirectToAction("ManageStores");
                        }

                    }
                }
            }
            return RedirectToAction("ManageStores");
        }
        public async Task<IActionResult> DeleteStores(int Id)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var service = await _Context.Stores.FirstOrDefaultAsync(x => x.StoreId == Id);
            if (service == null)
            {
                return RedirectToAction("ManageStores");
            }
            else
            {
                var prod = _Context.Products.Where(x => x.StoreId == Id).ToList();
                foreach (var p in prod)
                {
                    _Context.Remove(p);
                    await _Context.SaveChangesAsync();
                }
                _Context.Stores.Remove(service);
                await _Context.SaveChangesAsync();
                return RedirectToAction("ManageStores");
            }

        }
        #endregion

        #region Products
        public async Task<IActionResult> ManageProduct(int serviceId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
                ViewBag.ServiceId = serviceId;
                return View(_Context.Products.Where(x => x.StoreId == serviceId).ToList());

            }
            else
            {
                ViewBag.Layout = "Gest";
            }

                return RedirectToAction("Index");
          
        }
        public IActionResult CreateProduct(int serviceId)
        {
			ViewBag.ServiceId = serviceId;
			return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(string name, string desc, int serviceId, string temp, IFormFile image,int qtn)
        {
            if (image == null)
            {
                return RedirectToAction("ManageStores");
            }
            else
            {
                string? urname = HttpContext.Session.GetString("UserId");
                if (urname == null)
                {
                    return RedirectToAction("Index");
                }
                string s = "";
                using (var ms = new MemoryStream())
                {
                    await image.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    s = Convert.ToBase64String(fileBytes);
                    Product Stores = new Product();
                    Stores.Name = name;
                    Stores.Description = desc;
                    Stores.ImagePath = "data:image / png; base64," + s;
                    Stores.StoreId = serviceId;
                    Stores.Qtn = qtn;
                    Stores.Price = Math.Round(float.Parse(temp, System.Globalization.CultureInfo.InvariantCulture), 2);
                    await _Context.AddAsync(Stores);
                    await _Context.SaveChangesAsync();
                    return RedirectToAction("ManageStores");
                }
            }

        }
        public async Task<IActionResult> UpdateProduct(int Id)
        {

            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var product = await _Context.Products.FirstOrDefaultAsync(x => x.ProductId == Id);
            if (product == null)
            {
                return RedirectToAction("ManageStores");
            }
            else
            {
                return View(product);
            }

        }
        [HttpPost]
        public async Task<IActionResult> UpdateProduct(int Id, string name, string desc, string price, IFormFile image,int qtn)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                var service = await _Context.Products.FirstOrDefaultAsync(x => x.ProductId == Id);
                if (service != null)
                {
                    if (image == null)
                    {
                        service.Name = name;
                        service.Qtn = qtn;
                        service.Description = desc;
                        service.Price = Math.Round(float.Parse(price, System.Globalization.CultureInfo.InvariantCulture), 2);
                        _Context.Update(service);
                        await _Context.SaveChangesAsync();
                        return RedirectToAction("ManageStores");
                    }
                    else
                    {
                        string s = "";
                        using (var ms = new MemoryStream())
                        {
                            await image.CopyToAsync(ms);
                            var fileBytes = ms.ToArray();
                            s = Convert.ToBase64String(fileBytes);
                            service.Name = name;
                            service.Description = desc;
                            service.Price = Math.Round(float.Parse(price, System.Globalization.CultureInfo.InvariantCulture));
                            service.ImagePath = "data:image / png; base64," + s;
                            _Context.Update(service);
                            await _Context.SaveChangesAsync();
                            return RedirectToAction("ManageStores");
                        }

                    }
                }
            }
            return RedirectToAction("ManageStores");
        }
        public async Task<IActionResult> DeleteProduct(int Id)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var product = await _Context.Products.FirstOrDefaultAsync(x => x.ProductId == Id);
            if (product == null)
            {
                return RedirectToAction("ManageStores");
            }
            else
            {
                _Context.Products.Remove(product);
                await _Context.SaveChangesAsync();
                return RedirectToAction("ManageStores");
            }

        }
        #endregion

        #region PannerImage
        public IActionResult ManagePannerImage()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
                return View(_Context.PannerImages);
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
                return RedirectToAction("Index");
        }
        public IActionResult AddImage()
        {
            return View();  
        }
		[HttpPost]
        public async Task<IActionResult> AddImage(IFormFile image)
        {
            if (image != null)
            {
                string s = "";
                using (var ms = new MemoryStream())
                {
                    await image.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    s = Convert.ToBase64String(fileBytes);
                    PannerImage pannerImage = new PannerImage();
                    pannerImage.ImagePath = "data:image / png; base64," + s;
                    await _Context.AddAsync(pannerImage);
                    await _Context.SaveChangesAsync();
                }

            }
            return RedirectToAction("ManagePannerImage");
        }
        public async Task<IActionResult> DeleteImage(int Id)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var pannerImage = await _Context.PannerImages.FirstOrDefaultAsync(x => x.PannerImageId == Id);
            if (pannerImage == null)
            {
                return RedirectToAction("ManagePannerImage");
            }
            else
            {
                _Context.PannerImages.Remove(pannerImage);
                _Context.SaveChanges();
                return RedirectToAction("ManagePannerImage");
            }
        }
        #endregion

        #region Category
        public async Task<IActionResult> ManageCategory()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
                return View(_Context.Categories.ToList());
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
            return RedirectToAction("Index");
        }
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(string name, string description, IFormFile image)
        {

            if (image != null)
            {
                string s = "";
                using (var ms = new MemoryStream())
                {
                    await image.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    s = Convert.ToBase64String(fileBytes);
                    Category serviceType = new Category();
                    serviceType.Name = name;
                    serviceType.Description = description;
                    serviceType.ImagePath = "data:image / png; base64," + s;
                    await _Context.AddAsync(serviceType);
                    await _Context.SaveChangesAsync();
                }
            }
            return RedirectToAction("ManageCategory");
        }

        public async Task<IActionResult> UpdateCategory(int Id)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var serviceType = await _Context.Categories.FirstOrDefaultAsync(x => x.CategoryId == Id);
            if (serviceType == null)
            {
                return RedirectToAction("ManageCategory");
            }
            else
            {
                return View(serviceType);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategory(int Id, string name, string description, IFormFile image)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var serviceType = await _Context.Categories.FirstOrDefaultAsync(x => x.CategoryId == Id);
            if (serviceType == null)
            {
                return RedirectToAction("ManageCategory");
            }
            else
            {
                if (image != null)
                {
                    string s = "";
                    using (var ms = new MemoryStream())
                    {
                        await image.CopyToAsync(ms);
                        var fileBytes = ms.ToArray();
                        s = Convert.ToBase64String(fileBytes);
                        serviceType.Name = name;
                        serviceType.Description = description;
                        serviceType.ImagePath = "data:image / png; base64," + s;
                        await _Context.AddAsync(serviceType);
                        await _Context.SaveChangesAsync();
                    }
                }
            }

            return RedirectToAction("ManageCategory");
        }

        public async Task<IActionResult> DeleteCategory(int Id)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var serviceType = await _Context.Categories.FirstOrDefaultAsync(x => x.CategoryId == Id);
            if (serviceType == null)
            {
                return RedirectToAction("ManageCategory");
            }
            else
            {
                _Context.Categories.Remove(serviceType);
                await _Context.SaveChangesAsync();
                return RedirectToAction("ManageCategory");
            }
        }
        #endregion

        # region Offer
        public IActionResult CreateOffer(int prodId)
        {

            ViewBag.prodId = prodId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateOffer(int prodId, float percent, DateTime enddate)
        {

            var product = await _Context.Products.Where(x => x.ProductId == prodId).SingleOrDefaultAsync();
            if (product != null)
            {
                product.IsHaveOffer = true;
                product.DiscountPercent = percent;
                product.EndDate = enddate;
                _Context.Products.Update(product);
                _Context.SaveChanges();

            }
            return RedirectToAction("ManageStores");
        }

        public IActionResult DeleteOffer(int prodId)
        {
            var product = _Context.Products.Where(x => x.ProductId == prodId).SingleOrDefault();
            if (product != null)
            {
                product.IsHaveOffer = false;
                product.DiscountPercent = null;
                product.EndDate = null;
                _Context.Products.Update(product);
                _Context.SaveChanges();

            }
            return RedirectToAction("ManageStores");
        }

        #endregion

        #region Brands
        public async Task<IActionResult> ManageBrands()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userTypeId = HttpContext.Session.GetString("Role");
            if (userId != 0 && userTypeId == "User")
            {
                ViewBag.Layout = "User";
            }
            else if (userId != 0 && userTypeId == "Admin")
            {
                ViewBag.Layout = "Admin";
                return View(_Context.Brands.ToList());
            }
            else
            {
                ViewBag.Layout = "Gest";
            }
                return RedirectToAction("Index");
        }
        public IActionResult CreateBrands() { 
            return View(); 
        }
        [HttpPost]
        public async Task<IActionResult> CreateBrands(string name, IFormFile image)
        {

            if (image != null)
            {
                string s = "";
                using (var ms = new MemoryStream())
                {
                    await image.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    s = Convert.ToBase64String(fileBytes);
                    Brand brand = new Brand();
                    brand.Name = name;
                    brand.ImagePath = "data:image / png; base64," + s;
                    await _Context.AddAsync(brand);
                    await _Context.SaveChangesAsync();
                }
            }
            return RedirectToAction("ManageBrands");
        }

        public async Task<IActionResult> UpdateBrands(int Id)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var serviceType = await _Context.Brands.FirstOrDefaultAsync(x => x.BrandId == Id);
            if (serviceType == null)
            {
                return RedirectToAction("ManageBrands");
            }
            else
            {
                return View(serviceType);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBrands(int Id, string name, IFormFile image)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var barnd = await _Context.Brands.FirstOrDefaultAsync(x => x.BrandId == Id);
            if (barnd == null)
            {
                return RedirectToAction("ManageBrands");
            }
            else
            {
                if (image != null)
                {
                    string s = "";
                    using (var ms = new MemoryStream())
                    {
                        await image.CopyToAsync(ms);
                        var fileBytes = ms.ToArray();
                        s = Convert.ToBase64String(fileBytes);
                        barnd.Name = name;

                        barnd.ImagePath = "data:image / png; base64," + s;
                        await _Context.AddAsync(barnd);
                        await _Context.SaveChangesAsync();
                    }
                }
            }

            return RedirectToAction("ManageBrands");
        }

        public async Task<IActionResult> DeleteBrands(int Id)
        {
            string? urname = HttpContext.Session.GetString("UserId");
            if (urname == null)
            {
                return RedirectToAction("Index");
            }
            var brand = await _Context.Brands.FirstOrDefaultAsync(x => x.BrandId == Id);
            if (brand == null)
            {
                return RedirectToAction("ManageBrands");
            }
            else
            {
                _Context.Brands.Remove(brand);
                await _Context.SaveChangesAsync();
                return RedirectToAction("ManageBrands");
            }
        }
        #endregion


    }
}