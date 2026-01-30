using System.Text;
using TMPro;
using UnityEngine;

namespace CosmereHunt.Tasks
{
    public class TaskListUI : MonoBehaviour
    {
        public TMP_Text text;
        public LocalTaskRunner runner;

        private readonly StringBuilder sb = new StringBuilder();

        private void Awake()
        {
            if (text == null)
                text = GetComponent<TMP_Text>();
        }

        private void Update()
        {
            if (text == null || runner == null) return;

            sb.Clear();
            sb.AppendLine("Tasks:");

            for (int i = 0; i < runner.assigned.Count; i++)
            {
                var t = runner.assigned[i];
                if (t == null) continue;

                bool done = runner.completed.Contains(t);

                if (done)
                    sb.AppendLine($"<color=#7FFF7F> {t.displayName}</color>");
                else
                    sb.AppendLine($"- {t.displayName}");
            }

            text.text = sb.ToString();
        }
    }
}
