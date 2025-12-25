using Nooshgaah.BL.ViewModels;
using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.BL.IServices
{
    public interface IProductService
    {
        Task<List<ProductViewModel>> GetAllAsync();
        List<ProductViewModel> Search(List<ProductViewModel> products, string search);
    }

}
