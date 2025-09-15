using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using swift.Models;

namespace swift.Controllers
{
    public class DriverController : Controller
    {
        //
        // GET: /Driver/
       
        public ActionResult DriverHome()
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
      
        public ActionResult DriverCompliant()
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
                                                 join Driv in db.Drivers on com.Driver_id equals Driv.Driver_Id
                                                 where Driv.Email==email
                                                 select new complaintData { complaintID = com.Complaint_id, complaintRemarks = com.Complain, customerFirstName = Driv.Driver_First_Name, customerLastName = Driv.Driver_Last_Name, customerEmail = Driv.Email, customerPhone = Driv.Phone_Number, customerId = Driv.Driver_Id, complaintStatus = com.Complaint_Status, complaintDateTime = com.Complant_DateTime }).ToList();

                    model.Complaint = query;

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
        public ActionResult DriverCompliant(String fname, String email, String complaint)
        {


            if (!String.IsNullOrEmpty(fname) && !String.IsNullOrEmpty(email) && !String.IsNullOrEmpty(complaint))
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    int Dri = (from x in db.Drivers where x.Email  == email && x.Driver_First_Name == fname select x.Driver_Id).ToList()[0];
                    Complaint cm = new Complaint()
                    {
                        Complain = complaint,
                        User_type = 3,
                        Driver_id = Dri,
                        Complaint_Status = "inprocess",
                        Complant_DateTime = DateTime.Now
                    };
                    db.Complaints.Add(cm);
                    db.SaveChanges();
                    List<complaintData> query = (from com in db.Complaints
                                                 join Driv in db.Drivers on com.Driver_id equals Driv.Driver_Id
                                                 where Driv.Email==email
                                                 select new complaintData { complaintID = com.Complaint_id, complaintRemarks = com.Complain, customerFirstName = Driv.Driver_First_Name, customerLastName = Driv.Driver_Last_Name, customerEmail = Driv.Email, customerPhone = Driv.Phone_Number, customerId = Driv.Driver_Id, complaintStatus = com.Complaint_Status, complaintDateTime = com.Complant_DateTime }).ToList();

                    swift.Models.CompliantsViewModel model = new CompliantsViewModel();
                    model.Complaint = query;



                    ViewBag.success = "1";
                    return View(model);

                }

            }
            else
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    List<complaintData> query = (from com in db.Complaints
                                                 join Driv in db.Drivers on com.Driver_id equals Driv.Driver_Id
                                                 where com.User_type == 3
                                                 select new complaintData { complaintID = com.Complaint_id, complaintRemarks = com.Complain, customerFirstName = Driv.Driver_First_Name, customerLastName = Driv.Driver_Last_Name, customerEmail = Driv.Email, customerPhone = Driv.Phone_Number, customerId = Driv.Driver_Id, complaintStatus = com.Complaint_Status, complaintDateTime = com.Complant_DateTime }).ToList();

                    swift.Models.CompliantsViewModel model = new CompliantsViewModel();
                    model.Complaint = query;



                    ViewBag.success = "0";
                    return View(model);
                }
            }

        }

        public ActionResult Requests()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;

                using(Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    RequestViewModel model = new RequestViewModel();
                    var driver = (from x in db.Drivers where x.Email == email select x).ToList().FirstOrDefault();
                    var data = (from x in db.Orders
                                join y in db.Customers on x.Customer_id equals y.Customer_id
                                join z in db.cargoes on x.Cargo_type equals z.cargo_Id
                                join a in db.Vechicles_Type on x.fk_vehicletype equals a.Vechicle_type_Id
                                where x.IsAccepted == 1 && x.IsCancel == 0 && x.fk_Driver == driver.Driver_Id && x.fk_status != 6
                                select new RequesData
                                {
                                    Booking_Id = x.Booking_Id,
                                    CargoType = z.cargo_type,
                                    CustomerContact = y.Phone_Number,
                                    CustomerEmail = y.Customer_Email,
                                    CustomerId = y.Customer_id,
                                    CustomerName = y.Customer_First_Name + " " + y.Customer_last_Name,
                                    Date_Of_Booking = x.Date_Of_Booking,
                                    description = x.Cargo_details,
                                    destAddress = x.Destination_Address,
                                    destLocation = x.Where_to,
                                    estDistance = x.Estimated_Distance,
                                    ReceiverAddress = x.Receiver_Address,
                                    ReceiverEmail = x.Receiver_Email,
                                    ReceiverName = x.Receiver_Name,
                                    ReceiverNumber = x.Receiver_Phone,
                                    srcAddress = x.Source_Address,
                                    srcLocation = x.where_from,
                                    VehicleType = a.Vechicle_Type,
                                    vehIcon = a.Vehicle_icon,
                                    weight = x.Cargo_Weight
                                }).ToList().FirstOrDefault();

                    if (data != null)
                    {
                        TempData["SelectedRequest"] = data.Booking_Id;
                        return RedirectToAction("AfterRequest", "Driver");
                    }
                    else
                    {
                        model.ordersList = (from x in db.Orders
                                            join y in db.Customers on x.Customer_id equals y.Customer_id
                                            join z in db.cargoes on x.Cargo_type equals z.cargo_Id
                                            join a in db.Vechicles_Type on x.fk_vehicletype equals a.Vechicle_type_Id
                                            where x.IsAccepted == 0 && x.IsCancel == 0
                                            select new RequesData
                                            {
                                                Booking_Id = x.Booking_Id,
                                                CargoType = z.cargo_type,
                                                CustomerContact = y.Phone_Number,
                                                CustomerEmail = y.Customer_Email,
                                                CustomerId = y.Customer_id,
                                                CustomerName = y.Customer_First_Name + " " + y.Customer_last_Name,
                                                Date_Of_Booking = x.Date_Of_Booking,
                                                description = x.Cargo_details,
                                                destAddress = x.Destination_Address,
                                                destLocation = x.Where_to,
                                                estDistance = x.Estimated_Distance,
                                                ReceiverAddress = x.Receiver_Address,
                                                ReceiverEmail = x.Receiver_Email,
                                                ReceiverName = x.Receiver_Name,
                                                ReceiverNumber = x.Receiver_Phone,
                                                srcAddress = x.Source_Address,
                                                srcLocation = x.where_from,
                                                VehicleType = a.Vechicle_Type,
                                                vehIcon = a.Vehicle_icon,
                                                weight = x.Cargo_Weight
                                            }).ToList();
                        return View(model);
                    }

                    
                }
            }
            else
            {
                return RedirectToAction("login", "Home");
            }
        }
        [HttpPost]
        public ActionResult Requests(String selectedRequest)
        {
            if(!String.IsNullOrEmpty(selectedRequest))
            {
                TempData["SelectedRequest"] = selectedRequest;
                int id = int.Parse(selectedRequest);

                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    String email = Request.Cookies["user"]["email"].ToString();
                    var driver = (from x in db.Drivers where x.Email == email select x).ToList().FirstOrDefault();

                    var request = (from x in db.Orders where x.Booking_Id == id select x).ToList().FirstOrDefault();
                    request.IsAccepted = 1;
                    request.fk_status = 2;
                    request.fk_Driver = driver.Driver_Id;
                    db.SaveChanges();
                }
                return RedirectToAction("AfterRequest", "Driver");
            }
            else 
            {
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    RequestViewModel model = new RequestViewModel();

                    model.ordersList = (from x in db.Orders
                                        join y in db.Customers on x.Customer_id equals y.Customer_id
                                        join z in db.cargoes on x.Cargo_type equals z.cargo_Id
                                        join a in db.Vechicles_Type on x.fk_vehicletype equals a.Vechicle_type_Id
                                        where x.IsAccepted == 0 && x.IsCancel == 0
                                        select new RequesData
                                        {
                                            Booking_Id = x.Booking_Id,
                                            CargoType = z.cargo_type,
                                            CustomerContact = y.Phone_Number,
                                            CustomerEmail = y.Customer_Email,
                                            CustomerId = y.Customer_id,
                                            CustomerName = y.Customer_First_Name + " " + y.Customer_last_Name,
                                            Date_Of_Booking = x.Date_Of_Booking,
                                            description = x.Cargo_details,
                                            destAddress = x.Destination_Address,
                                            destLocation = x.Where_to,
                                            estDistance = x.Estimated_Distance,
                                            ReceiverAddress = x.Receiver_Address,
                                            ReceiverEmail = x.Receiver_Email,
                                            ReceiverName = x.Receiver_Name,
                                            ReceiverNumber = x.Receiver_Phone,
                                            srcAddress = x.Source_Address,
                                            srcLocation = x.where_from,
                                            VehicleType = a.Vechicle_Type,
                                            vehIcon = a.Vehicle_icon,
                                            weight = x.Cargo_Weight
                                        }).ToList();
                    return View(model);
                }
            }
        }
        public ActionResult AfterRequest()
        {
            if (Request.Cookies["user"] != null)
            {
                String name = Request.Cookies["user"]["name"].ToString();
                String email = Request.Cookies["user"]["email"].ToString();
                String role = Request.Cookies["user"]["role"].ToString();

                @ViewBag.Username = name;
                @ViewBag.Email = email;
                @ViewBag.Role = role;

                if(TempData["SelectedRequest"]!=null)
                {
                    using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    String index = TempData["SelectedRequest"].ToString();
                    int id = int.Parse(index);
                    AfterRequestViewModel model = new AfterRequestViewModel();
                    var driver = (from x in db.Drivers where x.Email == email select x).ToList().FirstOrDefault();
                    var data = (from x in db.Orders
                                        join y in db.Customers on x.Customer_id equals y.Customer_id
                                        join z in db.cargoes on x.Cargo_type equals z.cargo_Id
                                        join a in db.Vechicles_Type on x.fk_vehicletype equals a.Vechicle_type_Id
                                        where x.IsAccepted == 1 && x.IsCancel == 0 && x.Booking_Id==id && x.fk_Driver==driver.Driver_Id && x.fk_status!=6
                                        select new RequesData
                                        {
                                            Booking_Id = x.Booking_Id,
                                            CargoType = z.cargo_type,
                                            CustomerContact = y.Phone_Number,
                                            CustomerEmail = y.Customer_Email,
                                            CustomerId = y.Customer_id,
                                            CustomerName = y.Customer_First_Name + " " + y.Customer_last_Name,
                                            Date_Of_Booking = x.Date_Of_Booking,
                                            description = x.Cargo_details,
                                            destAddress = x.Destination_Address,
                                            destLocation = x.Where_to,
                                            estDistance = x.Estimated_Distance,
                                            ReceiverAddress = x.Receiver_Address,
                                            ReceiverEmail = x.Receiver_Email,
                                            ReceiverName = x.Receiver_Name,
                                            ReceiverNumber = x.Receiver_Phone,
                                            srcAddress = x.Source_Address,
                                            srcLocation = x.where_from,
                                            VehicleType = a.Vechicle_Type,
                                            vehIcon = a.Vehicle_icon,
                                            weight = x.Cargo_Weight,
                                            BookingStatus = x.fk_status,
                                            estFare = x.Estimated_Fare,
                                            DriverID = x.fk_Driver
                                        }).ToList().FirstOrDefault();


                    model.Booking_Id = data.Booking_Id;
                    model.CustomerName = data.CustomerName;
                    model.srcLocation = data.srcLocation;
                    model.destLocation = data.destLocation;
                    model.CustomerContact = data.CustomerContact;
                    model.CustomerEmail = data.CustomerEmail;
                    model.CargoType = data.CargoType;
                    model.ReceiverName = data.ReceiverName;
                    model.ReceiverNumber = data.ReceiverNumber;
                    model.ReceiverAddress = data.ReceiverAddress;
                    model.BookingStatus = data.BookingStatus;
                    model.estFare = data.estFare.ToString();
                    model.Driver_ID = data.DriverID.ToString();
                    model.estDistance = data.estDistance;

                    return View(model);
                }
                }
                else
                {
                    return RedirectToAction("Requests", "Driver");
                }
                

            }
            else
            {
                return RedirectToAction("login", "Home");
            }
        }

        [HttpPost]
        public ActionResult cancelRequest(String id)
        {
            using (Cargo_dbEntities db = new Cargo_dbEntities())
            {
                if (!String.IsNullOrEmpty(id))
                {
                    int index = int.Parse(id);

                    var request = (from x in db.Orders where x.Booking_Id == index select x).FirstOrDefault();
                    request.fk_status = 8;
                    request.IsAccepted = 0;
                    db.SaveChanges();
                }
                return RedirectToAction("Requests", "Driver");
            }
        }

        [HttpPost]
        public ActionResult endRequest(String id,String code)
        {
            using (Cargo_dbEntities db = new Cargo_dbEntities())
            {
                if (!String.IsNullOrEmpty(id) && !String.IsNullOrEmpty(code))
                {
                    int index = int.Parse(id);

                    var request = (from x in db.Orders where x.Booking_Id == index select x).FirstOrDefault();
                    string s_code = request.Booking_Id +""+request.fk_Driver;
                    if (s_code.Equals(code))
                    {


                        request.fk_status = 6;
                        db.SaveChanges();
                        return RedirectToAction("Requests", "Driver");
                    }
                    else
                    {
                        return Content("error");
                    }
                }
                else
                {
                    return Content("error");
                }
            }
        }

        [HttpPost]
        public ActionResult arriveRequest(String id)
        {
            using (Cargo_dbEntities db = new Cargo_dbEntities())
            {
                if (!String.IsNullOrEmpty(id))
                {
                    int index = int.Parse(id);

                    var request = (from x in db.Orders where x.Booking_Id == index select x).FirstOrDefault();
                    request.fk_status = 4;
                    db.SaveChanges();
                }
                return RedirectToAction("Requests", "Driver");
            }
        }
        [HttpPost]
        public ActionResult startRequest(String id)
        {
            using (Cargo_dbEntities db = new Cargo_dbEntities())
            {
                if (!String.IsNullOrEmpty(id))
                {
                    int index = int.Parse(id);

                    var request = (from x in db.Orders where x.Booking_Id == index select x).FirstOrDefault();
                    request.fk_status = 5;
                    db.SaveChanges();
                }
                return RedirectToAction("Requests", "Driver");
            }
        }

        [HttpPost]
        public ActionResult UpdateLocation(String lats,String lngs,String Booking)
        {
            try
            {
                String email = Request.Cookies["user"]["email"].ToString();
                using (Cargo_dbEntities db = new Cargo_dbEntities())
                {
                    var driver = (from x in db.Drivers where x.Email == email select x).ToList().FirstOrDefault();
                    location lc = new location()
                    {
                        fk_driver = driver.Driver_Id,
                        lat = float.Parse(lats),
                        lng = float.Parse(lngs),
                        Order_id = int.Parse(Booking)
                    };
                    db.locations.Add(lc);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                return Content("error : " + ex.ToString());
            }
            return Content("success");
            
        }


        public ActionResult DriverProfile()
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
                                              join cus in db.Drivers on com.fk_Driver equals cus.Driver_Id
                                              where cus.Email == email
                                              select new TotalRides { BookingID = com.Booking_Id, CargoDetails = com.Cargo_details, SrcAddress = com.Source_Address, DesAddress = com.Destination_Address, Receiver = com.Receiver_Name, Receiver_Contact = com.Receiver_Phone, customerId = cus.Driver_Id, DateOfBooking = com.Date_Of_Booking }).ToList();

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