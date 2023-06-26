using UnityEngine;

namespace Game
{

    /// <summary>
    /// Settings for an order difficulty level.
    /// </summary>
    [System.Serializable]
    public struct OrderDifficulty
    {

        [Min(1)]
        public int itemsCount;

        [Min(1)]
        public int measures;

        [Tooltip("The amount of money earned if the order is fullfilled perfectly.")]
        public int money;

        [Tooltip("The amount of money earned if the order is fullfilled with the maximum order bonus.")]
        public int moneyBonus;

        [Tooltip("The amount of money earned if the order is fullfilled with the maximum order malus.")]
        public int moneyMalus;

        [Range(0, 1)]
        [Tooltip("The amount of satisfaction (as 1-ratio of the maximum satisfaction) earned if the order is fullfilled perfectly.")]
        public float satisfaction;

        [Range(0, 1)]
        [Tooltip("The amount of satisfaction (as 1-ratio of the maximum satisfaction) earned if the order is fullfilled with the maximum order bonus.")]
        public float satisfactionBonus;

        [Range(0, 1)]
        [Tooltip("The amount of satisfaction (as 1-ratio of the maximum satisfaction) earned if the order is fullfilled with the maximum order malus.")]
        public float satisfactionMalus;

    }

}