using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete
{
    public class BranchManager : IBranchService
    {
        private readonly IBranchDal _branchDal;
        private readonly ILocationDal _locationDal;

        public BranchManager(
            IBranchDal branchDal,
            ILocationDal locationDal)
        {
            _branchDal = branchDal;
            _locationDal = locationDal;
        }

        public async Task<List<Branch>> TGetAllAsync()
        {
            return await _branchDal.GetAllWithLocationAsync();
        }

        public async Task<Branch?> TGetByIdAsync(int id)
        {
            return await _branchDal.GetByIdAsync(id);
        }

        public async Task TInsertAsync(Branch entity)
        {
            entity.IsActive = true;

            await ValidateBranchAsync(entity);

            await _branchDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(Branch entity)
        {
            var branch = await _branchDal
                .GetByIdAsync(entity.BranchId);

            if (branch == null)
                throw new InvalidOperationException(
                    "Branch not found.");

            await ValidateBranchAsync(entity);

            if (!entity.IsActive)
            {
                await CheckActiveCarsAsync(entity.BranchId);
            }

            branch.BranchName = entity.BranchName;
            branch.Address = entity.Address;
            branch.Phone = entity.Phone;
            branch.ImageUrl = entity.ImageUrl;
            branch.LocationId = entity.LocationId;
            branch.IsAirportBranch = entity.IsAirportBranch;
            branch.IsFeatured = entity.IsFeatured;
            branch.IsActive = entity.IsActive;

            await _branchDal.UpdateAsync(branch);
        }

        public async Task TDeleteAsync(int id)
        {
            var branch = await _branchDal.GetByIdAsync(id);

            if (branch == null)
                throw new InvalidOperationException(
                    "Branch not found.");

            await CheckActiveCarsAsync(id);

            branch.IsActive = false;

            await _branchDal.UpdateAsync(branch);
        }

        private async Task ValidateBranchAsync(Branch entity)
        {
            if (string.IsNullOrWhiteSpace(entity.BranchName))
                throw new InvalidOperationException(
                    "Enter a branch name.");

            entity.BranchName = entity.BranchName.Trim();

            if (entity.BranchName.Length < 2 ||
                entity.BranchName.Length > 150)
                throw new InvalidOperationException(
                    "The branch name must be between 2 and 150 characters.");

            if (string.IsNullOrWhiteSpace(entity.Address))
                throw new InvalidOperationException(
                    "Enter the branch address.");

            entity.Address = entity.Address.Trim();

            if (entity.Address.Length > 500)
                throw new InvalidOperationException(
                    "The address cannot exceed 500 characters.");

            if (entity.LocationId <= 0)
                throw new InvalidOperationException(
                    "Select a location.");

            var location = await _locationDal
                .GetByIdAsync(entity.LocationId);

            if (location == null)
                throw new InvalidOperationException(
                    "The selected location was not found.");

            if (entity.IsActive && !location.IsActive)
                throw new InvalidOperationException(
                    "An active branch requires an active location.");

            bool exists = await _branchDal.ExistsAsync(
                entity.BranchName,
                entity.LocationId,
                entity.BranchId);

            if (exists)
                throw new InvalidOperationException(
                    "A branch with this name already exists at this location.");
        }

        private async Task CheckActiveCarsAsync(int branchId)
        {
            bool hasActiveCars = await _branchDal
                .HasActiveCarsAsync(branchId);

            if (hasActiveCars)
                throw new InvalidOperationException(
                    "You cannot deactivate a branch with active cars.");
        }
    }
}
