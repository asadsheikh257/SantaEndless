using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SantaEndless.UI
{
    public abstract class SantaScreen : MonoBehaviour
    {
        public SantaPanel[] panels;
        public Canvas canvas;
        public EventSystem events;
        public SantaPanel feedback;
        public SantaSettings settings;
        public SantaUpgrades upgrades;
        public string CurrentPanel { get; private set; }
        public bool Ready { get; protected set; }
        Action feedbackDone;
        string feedbackReturn;
        public virtual void Show(string id)
        {
            foreach (var p in panels) if (p) p.gameObject.SetActive(p.id == id);
            CurrentPanel = id;
            if (events) events.SetSelectedGameObject(null);
        }
        public SantaPanel Panel(string id) { foreach (var p in panels) if (p && p.id == id) return p; return null; }
        public void Feedback(string title, string detail, Action done = null)
        {
            feedbackReturn = CurrentPanel;
            feedbackDone = done;
            feedback.Put("Heading", title); feedback.Put("Detail", detail); Show("ExistingFeedback");
        }
        protected bool Common(string action)
        {
            if (action == "feedbackDone") { var next = feedbackDone; feedbackDone = null; if (next != null) next(); else Show(feedbackReturn); return true; }
            return false;
        }
        public abstract void Command(string action, int argument = 0);
        public abstract System.Collections.IEnumerator Prepare(string route);
        public abstract void Reveal();
        public virtual void Suspend() { }
        public virtual void Restore() { Show(CurrentPanel); }
    }
}
