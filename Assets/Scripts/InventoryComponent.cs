using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class InventoryComponent 
{
    readonly List<ICollectible> items = new List<ICollectible>();

    public void Add(ICollectible item) => items.Add(item);
    public void Remove(ICollectible item) => items.Remove(item);

    // Πόσα αντικείμενα ενός τύπου έχει ο παίκτης.
    public int Count<T>() => items.OfType<T>().Count();
    public T First<T>() => items.OfType<T>().FirstOrDefault();

    public bool HasAccessCard
    {
        get => Count<AccessCard>() > 0;
        set
        {
            if (value && !HasAccessCard) Add(new AccessCard());
            if (!value) items.RemoveAll(i => i is AccessCard);
        }
    }
}