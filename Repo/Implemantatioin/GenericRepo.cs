using Web_524014_AhmedAli_Trail_A.Data;
using Web_524014_AhmedAli_Trail_A.Repo.Interface;

namespace Web_524014_AhmedAli_Trail_A.Repo.Implemantatioin
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly AppDbContext _context;
        public GenericRepo(AppDbContext context)
        {
            _context = context;
        }
        public T ADD(T entity)
        {
           _context.Set<T>().Add(entity);
            return entity;
        }

        public void Delete(int Id)
        {
            var x = _context.Set<T>().Find(Id);
            _context.Remove(x);
            _context.SaveChanges();
        }

        public List<T> GetAll()
        {
           var x = _context.Set<T>().ToList();
            return x;
        }

        public T GetByID(int id)
        {
            var x = _context.Set<T>().Find(id);
            return x;
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(T Id)
        {
            //var x = _context.Set<T>().Find(Id);
            _context.Update(Id);

        }
    }
}
