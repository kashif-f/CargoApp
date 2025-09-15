using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using swift.Models;

namespace swift.Controllers
{
    public class CustomerController : Controller
    {
        public ActionResult CustomerHome()
        {
            if (Request.Cookies["user"] != null)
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
        public ActionResult Booking()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;

                BookingViewModel model = new BookingViewModel();

                using(Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var data = (from x in db.cargoes select x).Select(x=> new SelectListItem {Text=x.cargo_type,Value=x.cargo_Id.ToString() }).ToList();
                    model.CargoType = data;

                    var vehtype = (from x in db.Vechicles_Type select x).ToList();
                    model.vehicleType = vehtype;
                    var cust = (from x in db.Customers where x.Customer_Email==email select x).FirstOrDefault();
                    var order = (from x in db.Orders where x.Customer_id == cust.Customer_id && x.IsCancel==0 && x.fk_status!=6 select x).FirstOrDefault();
                    if(order!=null)
                    {
                        TempData["bookingID"] = order.Booking_Id;
                        @ViewBag.success = "1";
                        return RedirectToAction("AfterBooking", "Customer");
                    }
                        

                }

                @ViewBag.success = "0";
                return View(model);
            }
            else
            {
                return RedirectToAction("login", "Home");
            }
        }

        [HttpPost]
        public ActionResult Booking(BookingViewModel model)
        {
            String a = model.srcLocation;
            String b = model.srcAddress;
            String c = model.destLocation;
            String d = model.destAddress;
            String e = model.SelectedVehicleType;
            String f = model.SelectedCargoType;
            String g = model.weight;
            String h = model.description;
            String i = model.ReceiverName;
            String j = model.ReceiverAddress;
            String k = model.ReceiverNumber;
            String l = model.ReceiverEmail;
            String m = model.estFare;
            String n = model.estDistance;
            String o = model.estTime;

            if(!String.IsNullOrEmpty(a) && !String.IsNullOrEmpty(b) && !String.IsNullOrEmpty(c) && !String.IsNullOrEmpty(d) &&
                !String.IsNullOrEmpty(e) && !String.IsNullOrEmpty(f) && !String.IsNullOrEmpty(g) && !String.IsNullOrEmpty(h) &&
                !String.IsNullOrEmpty(i) && !String.IsNullOrEmpty(j) && !String.IsNullOrEmpty(k) && !String.IsNullOrEmpty(l) &&
                !String.IsNullOrEmpty(m) && !String.IsNullOrEmpty(n) && !String.IsNullOrEmpty(o))
            {

                int fare = int.Parse(m.Replace("Rs.", "").Trim());
                String dist = n.Replace("km", "").Trim();
                String time = o.Trim();
                int cargoId = int.Parse(f);
                int vehType = int.Parse(e);
                using(Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    String email = Request.Cookies["user"]["email"].ToString();
                    var customer = (from x in db.Customers where x.Customer_Email == email select x.Customer_id).ToList().FirstOrDefault();
                    Order order = new Order()
                    {
                        Cargo_type = cargoId,
                        Cargo_details = h,
                        Cargo_Weight = g,

                        Customer_id = customer,
                        
                        Date_Of_Booking = DateTime.Now,
                        
                        Estimated_Distance = dist,
                        Estimated_Time = time,
                        Estimated_Fare = fare,
                        
                        fk_vehicletype = vehType,
                        
                        where_from = a,
                        Where_to = c,

                        Receiver_Name = i,
                        Receiver_Address = j,
                        Receiver_Phone = k,
                        Receiver_Email = l,
                        Source_Address = b,
                        Destination_Address = d,
                        fk_status = 1
                    };
                    
                    db.Orders.Add(order);
                    db.SaveChanges();
                    return RedirectToAction("AfterBooking", "Customer");
                }





            }
            else
            {
                @ViewBag.success = "0";
            }






            BookingViewModel mod = new BookingViewModel();

            using (Cargo_dbEntities db = new Cargo_dbEntities())
            {
                var data = (from x in db.cargoes select x).Select(x => new SelectListItem { Text = x.cargo_type, Value = x.cargo_Id.ToString() }).ToList();
                mod.CargoType = data;

                var vehtype = (from x in db.Vechicles_Type select x).ToList();
                mod.vehicleType = vehtype;

            }


            return View(mod);
        }

        public ActionResult CustomerCompliant()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;
                CompliantsViewModel model = new CompliantsViewModel();

                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {


                    List<complaintData> query = (from com in db.Complaints
                                 join cus in db.Customers on com.Customer_id equals cus.Customer_id
                                 where cus.Customer_Email==email
                                 select new complaintData { complaintID = com.Complaint_id,complaintRemarks= com.Complain,customerFirstName= cus.Customer_First_Name,customerLastName = cus.Customer_last_Name,customerEmail = cus.Customer_Email,customerPhone = cus.Phone_Number,customerId = cus.Customer_id, complaintStatus= com.Complaint_Status,complaintDateTime = com.Complant_DateTime }).ToList();

                    model.Complaint = query;

                    //var data = (from x in db.Complaints select x).Select(x => new SelectListItem { Text = x., Value = x.cargo_Id.ToString() }).ToList();
                    //model.Complaint = data;

                    //var vehtype = (from x in db.Vechicles_Type select x).ToList();
                    //model.vehicleType = vehtype;

                }

                ViewBag.success = "0";
                return View(model);
            }
            else
            {
                return RedirectToAction("login", "Home");
            }
        }

        [HttpPost]
        public ActionResult CustomerCompliant(String fname, String email, String complaint)
        {


            if(!String.IsNullOrEmpty(fname) && !String.IsNullOrEmpty(email) && !String.IsNullOrEmpty(complaint))
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    int cust = (from x in db.Customers where x.Customer_Email==email && x.Customer_First_Name==fname select x.Customer_id).ToList()[0];
                    Complaint cm = new Complaint()
                        {
                            Complain = complaint,
                            User_type = 2,
                            Customer_id = cust,
                            Complaint_Status="inprocess",
                            Complant_DateTime = DateTime.Now
                        };
                    db.Complaints.Add(cm);
                    db.SaveChanges();
                    List<complaintData> query = (from com in db.Complaints
                                                 join cus in db.Customers on com.Customer_id equals cus.Customer_id
                                                 where cus.Customer_Email== email
                                                 select new complaintData { complaintID = com.Complaint_id, complaintRemarks = com.Complain, customerFirstName = cus.Customer_First_Name, customerLastName = cus.Customer_last_Name, customerEmail = cus.Customer_Email, customerPhone = cus.Phone_Number, customerId = cus.Customer_id, complaintStatus = com.Complaint_Status, complaintDateTime = com.Complant_DateTime }).ToList();

                    swift.Models.CompliantsViewModel model = new CompliantsViewModel();
                    model.Complaint = query;



                    ViewBag.success = "1";
                    return View(model);

                }
            
            }
            else
            {
                using(Cargo_dbEntities db =new Cargo_dbEntities())
                {
                    List<complaintData> query = (from com in db.Complaints
                                                 join cus in db.Customers on com.Customer_id equals cus.Customer_id
                                                 where com.User_type == 2
                                                 select new complaintData { complaintID = com.Complaint_id, complaintRemarks = com.Complain, customerFirstName = cus.Customer_First_Name, customerLastName = cus.Customer_last_Name, customerEmail = cus.Customer_Email, customerPhone = cus.Phone_Number, customerId = cus.Customer_id, complaintStatus = com.Complaint_Status, complaintDateTime = com.Complant_DateTime }).ToList();

                    swift.Models.CompliantsViewModel model = new CompliantsViewModel();
                    model.Complaint = query;



                    ViewBag.success = "0";
                    return View(model);
                }
            }

        }

        public ActionResult CustomerProfile()
        {
            if (Request.Cookies["user"] != null)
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

        public ActionResult AfterBooking()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;

                AfterBookingViewModel model = new AfterBookingViewModel();

                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var cust = (from x in db.Customers where x.Customer_Email == email select x).FirstOrDefault();

                    var orders = (from x in db.Orders where  x.Customer_id == cust.Customer_id where x.fk_status!=6 && x.IsCancel==0 select x).OrderByDescending(x => x.Date_Of_Booking).ToList();
                    if(orders.Count>0)
                    {
                        if (orders.FirstOrDefault().fk_status == 1)
                        {
                            @ViewBag.success = "0";
                            return View(model);
                        }
                        else if (orders.FirstOrDefault().fk_status > 1)
                        {
                            int id = orders.FirstOrDefault().Booking_Id;
                            var data = (from x in db.Orders
                                        join y in db.cargoes on x.Cargo_type equals y.cargo_Id
                                        join z in db.Drivers on x.fk_Driver equals z.Driver_Id
                                        join a in db.Order_status on x.fk_status equals a.status_id
                                        where x.Booking_Id == id && x.IsAccepted == 1 && x.IsCancel == 0
                                        select new
                                        {
                                            x.Booking_Id,
                                            x.where_from,
                                            x.Where_to,
                                            y.cargo_type,
                                            x.Receiver_Name,
                                            x.Receiver_Phone,
                                            x.Receiver_Address,
                                            z.Driver_First_Name,
                                            z.Phone_Number,
                                            z.Email,
                                            z.Driver_Id,
                                            a.status_name,
                                            x.Estimated_Distance,
                                            x.Estimated_Fare
                                        }).ToList().FirstOrDefault();
                            @ViewBag.success = "1";
                            if (data != null)
                            {
                                model.Booking_ID = data.Booking_Id.ToString();
                                model.srcLocation = data.where_from.ToString();
                                model.destLocation = data.Where_to.ToString();
                                model.Driver_ID = data.Driver_Id.ToString();
                                model.DriverName = data.Driver_First_Name.ToString();
                                model.DriverPhone = data.Phone_Number.ToString();
                                model.DriverEmail = data.Email.ToString();
                                model.CargoType = data.cargo_type.ToString();
                                model.ReceiverName = data.Receiver_Name.ToString();
                                model.ReceiverContact = data.Receiver_Phone.ToString();
                                model.ReceiverAddress = data.Receiver_Address.ToString();
                                model.RideStatus = data.status_name.ToUpper();
                                model.estDistance = data.Estimated_Distance.ToString();
                                model.estFare = data.Estimated_Fare.ToString();
                                return View(model);
                            }
                            else
                            {
                                return RedirectToAction("Booking", "Customer");
                            }
                           
                        }
                        else
                        {
                            @ViewBag.success = "0";
                            return View(model);
                        }
                    }
                    else
                    {
                        return RedirectToAction("Booking", "Customer");
                    }
                    
                }
            }
            else
            {
                return RedirectToAction("login", "Home");
            }
        }

        [HttpPost]
        public ActionResult CancelRequest(String id)
        {
            if(!String.IsNullOrEmpty(id))
            {

                int index = int.Parse(id);

                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var request = (from x in db.Orders where x.Booking_Id == index select x).FirstOrDefault();
                    if(request!=null)
                    {
                        request.fk_status = 7;
                        request.IsCancel = 1;
                        db.SaveChanges();
                    }
                    else
                    {
                        return Content("error");
                    }
                    
                }
                return Content("success");
            }
            else
            {
                return Content("error");
            }
        }
        [HttpPost]
        public ActionResult DriverLocation(String BookingID)
        {
            String location = "";
            if(!String.IsNullOrEmpty(BookingID))
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    int id = int.Parse(BookingID);
                    var loc = (from x in db.locations where x.Order_id == id select x).FirstOrDefault();
                    if (loc != null)
                    {
                        location = loc.lat + "," + loc.lng;
                    }
                }
            }
            
            return Content(location);
        }
        [HttpPost]
        public ActionResult RideStatus(String BookingID)
        {
            String location = "";
            if (!String.IsNullOrEmpty(BookingID))
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    int id = int.Parse(BookingID);
                    var loc = (from x in db.Orders join y in db.Order_status on x.fk_status equals y.status_id where x.Booking_Id == id select y.status_name).FirstOrDefault();
                    if (loc != null)
                    {
                        location = loc;
                    }
                }
            }

            return Content(location);
        }

        public ActionResult TotalRides()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;


                Rides model = new Rides();

                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {


                    List<TotalRides> query = (from com in db.Orders
                                              join cus in db.Customers on com.Customer_id equals cus.Customer_id
                                              where cus.Customer_Email == email
                                              select new TotalRides { BookingID = com.Booking_Id, CargoDetails = com.Cargo_details, SrcAddress = com.Source_Address, DesAddress = com.Destination_Address, Receiver = com.Receiver_Name, Receiver_Contact = com.Receiver_Phone, customerId = cus.Customer_id, DateOfBooking = com.Date_Of_Booking }).ToList();

                    model.Complaint = query;

                    //var data = (from x in db.Complaints select x).Select(x => new SelectListItem { Text = x., Value = x.cargo_Id.ToString() }).ToList();
                    //model.Complaint = data;

                    //var vehtype = (from x in db.Vechicles_Type select x).ToList();
                    //model.vehicleType = vehtype;

                }

                ViewBag.success = "0";
                return View(model);
            }
            else
            {
                return RedirectToAction("login", "Home");
            }
        }
    }
}