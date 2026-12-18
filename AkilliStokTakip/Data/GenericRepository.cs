using Microsoft.EntityFrameworkCore;

namespace AkilliStokTakip.Data;

public class GenericRepository<T> where T : class
{
    private readonly AkilliMarketDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(AkilliMarketDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public List<T> TumunuGetir() => _dbSet.AsNoTracking().ToList();

    public T? IdIleGetir(int id) => _dbSet.Find(id);

    public void Ekle(T entity) => _dbSet.Add(entity);

    public void Guncelle(T entity) => _dbSet.Update(entity);

    public void Sil(T entity) => _dbSet.Remove(entity);

    public int Kaydet() => _context.SaveChanges();
}