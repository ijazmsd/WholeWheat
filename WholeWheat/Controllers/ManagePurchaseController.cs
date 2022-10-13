using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WholeWheat.Helpers;
using WholeWheatRepository.Models;
using WholeWheatRepository.Repository;

namespace WholeWheat.Controllers
{
    public class ManagePurchaseController : Controller
    {
        // GET: ManagePurchase
        public ActionResult Index()
        {
            return View(new WholeWheatRepository.Models.DropDowns());
        }
        public ActionResult AddPurchase(int PurchaseId, DateTime PurchaseDate, int ProductId, int SubproductId, int SupplierId, int Quantity, decimal UnitCost, decimal Subtotal, string Attachmentimage, string Description, decimal Total, int CompanyId)
        {
            bool success = true;
            string errorMessage = "";
            var s = PurchaseRepository.InsertUpdatePurchaseproduct(PurchaseId, PurchaseDate, ProductId, SubproductId, SupplierId, Quantity, UnitCost, Subtotal, Attachmentimage, Description, Total, CompanyId).ToJson();
            return Json(new { Success = success, ErrorMessage = errorMessage, Response = s }, JsonRequestBehavior.DenyGet);
        }

        public ActionResult DeliveryBoyDetail_PartialView(int StatusID)
        {
            List<ManageDeliveryBoy> MyList = DeliveryBoyRepository.GetDeliveryBoy(StatusID);
            return View("DeliveryBoyDetail_PartialView", MyList);
        }
    }
}