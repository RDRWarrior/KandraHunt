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
            if (text == null) text = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            var sm = CosmereHunt.Core.ScenarioManager.Instance;
            if (sm != null && sm.SelectedLocalRole != null &&
                sm.SelectedLocalRole.teamType == CosmereHunt.Core.TeamType.Hunter)
            {
                gameObject.SetActive(false);
                return;
            }

            TryHook();
            Refresh();
        }

        private void OnDisable()
        {
            Unhook();
        }

        private void TryHook()
        {
            if (runner == null) runner = FindObjectOfType<LocalTaskRunner>();
            if (runner == null) return;

            // Prevent double-subscription
            runner.OnTasksAssigned -= Refresh;
            runner.OnTasksChanged -= Refresh;

            runner.OnTasksAssigned += Refresh;
            runner.OnTasksChanged += Refresh;
        }

        private void Unhook()
        {
            if (runner == null) return;
            runner.OnTasksAssigned -= Refresh;
            runner.OnTasksChanged -= Refresh;
        }

        public void Refresh()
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
                    sb.AppendLine($"<color=#7FFF7F>- {t.displayName}</color>");
                else
                    sb.AppendLine($"- {t.displayName}");
            }

            text.text = sb.ToString();
        }
    }
}
