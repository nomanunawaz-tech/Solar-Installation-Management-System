using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class WorkOrderBL
    {
        private readonly WorkOrderDAL _dal = new();

        public List<WorkOrder> GetAll() => _dal.GetAll();

        public WorkOrder? GetById(int id) => _dal.GetById(id);

        public string? Validate(WorkOrder w)
        {
            if (w.InstallationId <= 0) return "Select an installation.";
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(w.WorkOrderNumber, "Work order number"),
                ValidationHelper.RequireText(w.WorkType, "Work type"),
                ValidationHelper.RequireText(w.Status, "Status"));
        }

        public (bool ok, string msg) Save(WorkOrder w)
        {
            var err = Validate(w);
            if (err != null) return (false, err);

            if (w.WorkOrderId == 0)
            {
                w.CreatedBy = AppSession.UserId;
                int id = _dal.Insert(w);
                w.WorkOrderId = id;
                return (true, "Work order saved.");
            }

            if (!_dal.Update(w))
                return (false, "Could not update work order.");
            return (true, "Work order updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid work order.");
            if (!_dal.Delete(id)) return (false, "Could not delete work order.");
            return (true, "Work order deleted.");
        }

        public string GenerateNumber()
        {
            return "WO-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}
