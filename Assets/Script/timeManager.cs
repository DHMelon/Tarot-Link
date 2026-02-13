using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class timeManager : MonoBehaviour
{
    public static timeManager _instance;
    private void Awake() {
        _instance = this;
    }

    /// <summary>
    /// Check all of your known contacts for the favorite card
    /// </summary>
    /// <returns>Card name</returns>
    public string favoriteCard() {
        var LIST = person.everyoneYouKnow;
        
        Dictionary<string, int> CARDS = new Dictionary<string, int>();
        foreach (var per in LIST) {
            if (!CARDS.TryAdd(per.CARD, per.LINKPOINT)) {
                CARDS[per.CARD] += per.LINKPOINT;
            }
        }
        
        return CARDS.OrderByDescending(x => x.Value).First().Key;
    }
    
    
    /// <summary>
    /// Get the first element of the weighted list (best option)
    /// </summary>
    /// <returns>Best option</returns>
    public person bestToOption() {
        return getSortedWeights().First().Key;
    }

    
    /// <summary>
    /// Weighted check that sorts everyone in your personal lists
    /// </summary>
    /// <returns>Sorted dict with the weight values</returns>
    public Dictionary<person, float> getSortedWeights()
    {
        var weightedDictionary = new Dictionary<person, float>();

        foreach (var _person in person.everyoneYouKnow)
        {
            var timePassed = DateTime.UtcNow - _person.lastSeen;
            float linkCurve = (float)Math.Pow(_person.LINK_LEVEL, 1.5);
            float weight = linkCurve * (float)timePassed.TotalDays;
            weightedDictionary[_person] = weight;
        }

        return weightedDictionary
            .OrderByDescending(kvp => kvp.Value)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
    }
}