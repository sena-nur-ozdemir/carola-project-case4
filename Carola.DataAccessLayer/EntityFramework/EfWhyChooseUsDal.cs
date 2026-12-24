using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Concrete;
using Carola.DataAccessLayer.Context;
using Carola.EntityLayer.Entities;

namespace Carola.DataAccessLayer.EntityFramework
{
    public class EfWhyChooseUsDal
        : GenericRepository<WhyChooseUs>, IWhyChooseUsDal
    {
        public EfWhyChooseUsDal(CarolaContext context)
            : base(context)
        {
        }
    }
}