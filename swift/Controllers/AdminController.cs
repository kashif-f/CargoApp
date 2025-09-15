using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using swift.Models;

namespace swift.Controllers
{
    public class AdminController : Controller
    {
        //
        // GET: /Admin/
        public ActionResult Dashboard()
        {
            if(Request.Cookies["user"]!=null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;


            }
            else
            {
                return RedirectToAction("login", "Home");
            }
           

            return View();
        }
        public ActionResult ContactUsList()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;


                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var data = (from x in db.contact_us select x).ToList();
                    return View(data);
                }

            }
            else
            {
                return RedirectToAction("login", "Home");
            }
            
        }
        [HttpPost]
        public ActionResult ContactUsList(String replyId, String replyEmail, String replyMessage)
        {
            if (!String.IsNullOrEmpty(replyEmail) && !String.IsNullOrEmpty(replyMessage) && !String.IsNullOrEmpty(replyId))
            {
                using(Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    int id = int.Parse(replyId);
                    contact_us data = (from x in db.contact_us where x.contact_id == id select x).ToList().FirstOrDefault();
                    data.contact_reply = replyMessage;
                    db.SaveChanges();
                    var datas = (from x in db.contact_us select x).ToList();
                    return View(datas);
                 }
            }
            else
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var data = (from x in db.contact_us select x).ToList();
                    return View(data);
                }
            }
        }

     
    
        public ActionResult CustomerCompliantList()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;

                AdminList model = new AdminList();

                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    {


                        List<AdminComplaintList> query = (from com in db.Complaints
                                                          join cus in db.Customers on com.Customer_id equals cus.Customer_id
                                                          where com.User_type == 2
                                                          select new AdminComplaintList
                                                          {
                                                              complaintID = com.Complaint_id,
                                                              First_Name = cus.Customer_First_Name,
                                                              Last_Name = cus.Customer_last_Name,
                                                              CustomerEmail = cus.Customer_Email,
                                                              Complaint = com.Complain,
                                                              complaintStatus = com.Complaint_Status,
                                                              complaintDateTime = com.Complant_DateTime,
                                                              customerPhone = cus.Phone_Number,
                                                          }).ToList();

                        model.Complaints = query;



                    }

                    ViewBag.success = "0";
                    return View(model);
                }



            }
            else
            {
                return RedirectToAction("login", "Home");
            }



        }

        public ActionResult DriverCompliantList()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;

                AdminList model = new AdminList();

                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    {


                        List<AdminComplaintList> query = (from com in db.Complaints
                                                          join cus in db.Drivers on com.Driver_id equals cus.Driver_Id
                                                          where com.User_type == 3
                                                          select new AdminComplaintList
                                                          {
                                                              complaintID = com.Complaint_id,
                                                              First_Name = cus.Driver_First_Name,
                                                              Last_Name = cus.Driver_Last_Name,
                                                              CustomerEmail = cus.Email,
                                                              Complaint = com.Complain,
                                                              complaintStatus = com.Complaint_Status,
                                                              complaintDateTime = com.Complant_DateTime,
                                                              customerPhone = cus.Phone_Number,
                                                          }).ToList();

                        model.Complaints = query;



                    }

                    ViewBag.success = "0";
                    return View(model);
                }



            }
            else
            {
                return RedirectToAction("login", "Home");
            }



        }

        public ActionResult TotalCustomer()
        {
            using (Cargo_dbEntities db = new Cargo_dbEntities())
            {
                var data = (from x in db.Customers
                            select x).ToList();
                return View(data);
            }

        }

        public ActionResult TotalDriver()
        {
            using (Cargo_dbEntities db = new Cargo_dbEntities())
            {
                var data = (from x in db.Drivers
                            select x).ToList();
                return View(data);
            }
        }

        public ActionResult TotalOrders()
        {
            using (Cargo_dbEntities db = new Cargo_dbEntities())
            {
                var data = (from x in db.Orders
                            select x).ToList();
                return View(data);
            }
        }

        public ActionResult TotalCompliants()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;

                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var data = (from x in db.Complaints
                                select x).ToList();
                    return View(data);
                }

            }
            else
            {
                return RedirectToAction("login", "Home");
            }


        }
    }
}