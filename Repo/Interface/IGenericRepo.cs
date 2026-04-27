namespace Web_524014_AhmedAli_Trail_A.Repo.Interface
{
    public interface IGenericRepo<T> where T : class 
    {
        List<T> GetAll();
        T GetByID(int id);
        T ADD(T entity); 
        void Delete( int Id);
        void Update(T id);

        void Save(); 



    }
}
