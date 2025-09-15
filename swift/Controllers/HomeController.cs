using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using swift.Models;

namespace swift.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            ViewBag.success = "0";
            return View();
        }



        public ActionResult login()
        {
            ViewBag.Message = "Your login  page.";

            HttpCookie myCookie = new HttpCookie("user");
            myCookie.Expires = DateTime.Now.AddDays(-1d);
            Response.SetCookie(myCookie);
            Response.Cookies.Add(myCookie);

            return View();
        }

        public ActionResult signup()
        {
            ViewBag.Message = "Your signup  page.";
            ViewBag.success = "0";
            return View();
        }

        public ActionResult recoverPassword()
        {
            ViewBag.Message = "Your signup  page.";
           // ViewData["error"] = "The code have been sent to your selected device";
            return View();
        }

        public ActionResult DriverLogin()
        {
            ViewBag.Message = "Your signup  page.";
            ViewBag.success = "0";
            return View();
        }

        [HttpPost]
        public ActionResult login(String login_user, String login_password)
        {
            if(!String.IsNullOrEmpty(login_user) && !String.IsNullOrEmpty(login_password))
            {
                using(Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var data = (from x in db.logins where x.login_username == login_user && x.login_password == login_password select x).ToList();
                    if(data.Count>0)
                    {
                        var userCookie = new HttpCookie("user");
                        userCookie.Values.Add("id", data[0].login_id.ToString());
                        userCookie.Values.Add("name",data[0].login_name);
                        userCookie.Values.Add("email", data[0].login_email);
                        userCookie.Values.Add("role", data[0].fk_logintype.ToString());

                        userCookie.Expires.AddDays(2);
                        Response.SetCookie(userCookie);
                        Response.Cookies.Add(userCookie);

                        if (data[0].fk_logintype.ToString().Equals("1"))
                        {

                            
                            return RedirectToAction("Dashboard", "Admin");
                        }
                        else if (data[0].fk_logintype.ToString().Equals("2"))
                        {
                            
                            return RedirectToAction("Booking", "Customer");
                        }
                        else if (data[0].fk_logintype.ToString().Equals("3"))
                        {
                            
                            return RedirectToAction("Requests", "Driver");
                        }
                        

                    }
                }
            }
            
            return View();
        }


        [HttpPost]
        public ActionResult Contact(ContactViewModel login)
        {
            // Do what you will with the login model
            string a = login.UserName;
            string b = login.Email;
            string c  = login.Phone;
            string d = login.Subject;
            string f = login.Message;

            if (!String.IsNullOrEmpty(a) && !String.IsNullOrEmpty(b) && !String.IsNullOrEmpty(f))
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    contact_us cu = new contact_us()
                    {
                        contact_name = a,
                        contact_email = b,
                        contact_message = f,
                        contact_number = c,
                        contact_subject = d,
                        contact_datetime = DateTime.Now
                    };

                    db.contact_us.Add(cu);
                    db.SaveChanges();
                }
            }
            ViewBag.success = "1";
            return View();
        }



        [HttpPost]
        public ActionResult Signup(SignupViewModels signup)
        {
            // Do what you will with the login model
            string a = signup.FirstName;
            string b = signup.LastName;
            string c = signup.Email;
            string d = signup.City;
            string e = signup.Adress;
            string f = signup.Phone;
            string g = signup.DateOfBirth;
            string h = signup.CNIC;
            string i = signup.Password;

            if (!String.IsNullOrEmpty(a) && !String.IsNullOrEmpty(b) && !String.IsNullOrEmpty(b) &&
                !String.IsNullOrEmpty(d) && !String.IsNullOrEmpty(e) && !String.IsNullOrEmpty(f) &&
                !String.IsNullOrEmpty(g) && !String.IsNullOrEmpty(h) && !String.IsNullOrEmpty(i)
                )
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var cust = (from x in db.Customers where x.Customer_CNIC == h || x.Customer_Email==c select x).ToList();
                    var login = (from x in db.logins where x.login_username == c select x).ToList();

                    if (cust.Count > 0 || login.Count > 0)
                    {
                        ViewBag.success = "2";
                        return View();
                    }
                    else
                    {
                        Customer cus = new Customer()
                        {
                            Customer_First_Name = a,
                            Customer_last_Name = b,
                            //City_id = d,
                            Address = e,
                            Phone_Number = f,
                            Customer_Email = c,
                            Date_Of_Birth = g,
                            Customer_CNIC = h,
                        };


                        db.Customers.Add(cus);
                        db.SaveChanges();

                        login log = new login()
                        {

                            login_email = c,
                            login_password = i,
                            login_name = a,
                            login_username = c,
                            fk_logintype = 2
                        };

                        db.logins.Add(log);
                        db.SaveChanges();
                    }
                    
                }
            }

            if (ModelState.IsValid)
            {
                //Do your stuff here. 

                ViewBag.success = "1";
                return View();

            }
            return View();
        }

        [HttpPost]
        public ActionResult DriverLogin(String fname, String lname, String email, String city,String paddress, String phone,String date,String cnic,String pwd)
        {
            // Do what you will with the login model
            string a = fname;
            string b = lname;
            string c = email;
            string d = city;
            string e = paddress;
            string f = phone;
            string g = date;
            string h = cnic;
            string i = pwd;

            if (!String.IsNullOrEmpty(a) && !String.IsNullOrEmpty(b) && !String.IsNullOrEmpty(b) &&
                !String.IsNullOrEmpty(d) && !String.IsNullOrEmpty(e) && !String.IsNullOrEmpty(f) &&
                !String.IsNullOrEmpty(g) && !String.IsNullOrEmpty(h) && !String.IsNullOrEmpty(i)
                )
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var cust = (from x in db.Drivers where x.Driver_CNIC == h && x.Email==c select x).ToList();
                    var login = (from x in db.logins where x.login_username == c select x).ToList();

                    if (cust.Count > 0 || login.Count>0)
                    {
                        ViewBag.success = "2";
                        return View();
                    }
                    else
                    {
                        Driver cus = new Driver()
                        {
                            Driver_First_Name = a,
                            Driver_Last_Name = b,
                            //City_id = d,
                            Driver_permanent_address = e,
                            Phone_Number = f,
                            Email = c,
                            Date_Of_Birth = g,
                            Driver_CNIC = h,
                        };


                        db.Drivers.Add(cus);
                        db.SaveChanges();

                        login log = new login()
                        {

                            login_email = c,
                            login_password = i,
                            login_name = a,
                            login_username = c,
                            fk_logintype = 3
                        };

                        db.logins.Add(log);
                        db.SaveChanges();
                    }

                }
            }

            if (ModelState.IsValid)
            {
                //Do your stuff here. 

                ViewBag.success = "1";
                return View();

            }
            return View();
        }

    }
}