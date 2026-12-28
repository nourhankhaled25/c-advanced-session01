namespace assignment_09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q 01
            /* generic class is a class defined with a type parameter so the actual type is specified when creating an instance, 
                 Reuse the same code across different data types without duplication, better performance (no boxing/unboxing).
              */
            #endregion

            #region Q 03

            // Multiple type parameters let a class or method take more than one generic type at the same time.
            #endregion

            #region Q 07
            //It requires T to be a non-nullable value type like struct 

            #endregion

            #region Q 13
            // default keyword returns the default value of T: null for reference types, and zeroed fields for value types.
           
            #endregion
        }

        #region Q 04
        // generic method is a method defined with a type parameter so the actual type is specified when calling the method.
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        #endregion

        #region Q 05
        public static T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) >= 0 ? a : b;
        }
        #endregion
    }

    #region Q 06
    // generic interface defines methods or properties using a type parameter
    public interface IRepository<T>
    {
        void Add(T item);
        T GetById(int id);
        List<T> GetAll();
    }
    #endregion

    #region Q 02
    public class Container<T>
    {
        private List<T> numbers = new();

        public void Add(T num)
        {
            numbers.Add(num);
        }

        public List<T> GetAll()
        {
            return numbers;
        }
    }
    #endregion

    #region Q 03
    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
    #endregion

    #region Q 07
    //It requires T to be a non-nullable value type like struct 
    public class evenHold<T> where T : struct
    {
        public T Value { get; set; }
        public evenHold(T value)
        {
            Value = value;
        }
    }
    #endregion

    #region Q 08
    // It requires T to be a reference type (class, interface, delegate, or array).
    public class ReferenceBox<T> where T : class
    {
        public T? Item { get; set; }
    }
    #endregion

    #region Q 09
    // It requires T to have a public parameterless constructor so you can use new T().
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
    #endregion

    #region Q 10
    // It requires T to implement a specific interface so you can call its members.
    public interface IDisposableItem
    {
        void Close();
    }

    public class Manager<T> where T : IDisposableItem
    {
        public void Finish(T item)
        {
            item.Close();
        }
    }
    #endregion

    #region Q 11
    // It requires T to inherit from a specific base class (or be that class itself).
    public class Entity
    {
        public int Id { get; set; }
    }

    public class Repository<T> where T : Entity
    {
        public int GetEntityId(T entity)
        {
            return entity.Id;
        }
    }
    #endregion

    #region Q 12
    // Separate constraints with commas in where T : ... (and put new() last if used).
    public class Service<T> where T : class, IDisposableItem, new()
    {
        public T CreateAndRun()
        {
            T obj = new T();
            obj.Close();
            return obj;
        }
    }
    #endregion

    #region Q 14
    public class SafeList<T>
    {
        private readonly List<T> _items = new();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public T? GetAt(int index)
        {
            if (index < 0 || index >= _items.Count)
                return default;

            return _items[index];
        }
    }
    #endregion
}
