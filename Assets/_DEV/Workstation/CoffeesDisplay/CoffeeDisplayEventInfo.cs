//using UnityEngine;

namespace Game
{

    /// <summary>
    /// 
    /// </summary>
    public struct CoffeeDisplayEventInfo
    {
        public CoffeeAsset coffee;
        public int index;
        public bool available;

        public CoffeeDisplayEventInfo(CoffeeAsset coffee, int index, bool available = true)
        {
            this.coffee = coffee;
            this.index = index;
            this.available = available;
        }
    }

}