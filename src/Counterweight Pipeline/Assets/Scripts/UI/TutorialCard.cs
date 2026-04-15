using UnityEngine;

namespace CounterweightPipeline.UI
{
    public class TutorialCard : MonoBehaviour
    {
        [SerializeField] private string title = "TITLE";
        [TextArea(2, 4)]
        [SerializeField] private string description = "Description text";
        [SerializeField] private float showDistance = 8f;
        [SerializeField] private float fadeDistance = 10f;

        private Camera mainCam;
        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle bgStyle;
        private Texture2D bgTex;

        private void Start()
        {
            mainCam = Camera.main;
        }

        private void OnGUI()
        {
            if (mainCam == null) return;

            float dist = Vector3.Distance(mainCam.transform.position, transform.position);
            if (dist > fadeDistance) return;

            Vector3 screenPos = mainCam.WorldToScreenPoint(transform.position);
            if (screenPos.z < 0) return;

            float alpha = 1f;
            if (dist > showDistance)
                alpha = 1f - (dist - showDistance) / (fadeDistance - showDistance);

            InitStyles(alpha);

            float x = screenPos.x;
            float y = Screen.height - screenPos.y;

            float boxW = 320;
            float boxH = 100;
            float bx = x - boxW * 0.5f;
            float by = y - boxH - 20;

            GUI.Box(new Rect(bx, by, boxW, boxH), "", bgStyle);
            GUI.Label(new Rect(bx + 10, by + 8, boxW - 20, 30), title, titleStyle);
            GUI.Label(new Rect(bx + 10, by + 38, boxW - 20, 55), description, bodyStyle);
        }

        private void InitStyles(float alpha)
        {
            if (titleStyle == null)
            {
                titleStyle = new GUIStyle(GUI.skin.label);
                bodyStyle = new GUIStyle(GUI.skin.label);
                bgStyle = new GUIStyle(GUI.skin.box);
            }

            titleStyle.fontSize = 18;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.normal.textColor = new Color(1f, 1f, 1f, alpha);
            titleStyle.alignment = TextAnchor.MiddleLeft;

            bodyStyle.fontSize = 13;
            bodyStyle.wordWrap = true;
            bodyStyle.normal.textColor = new Color(0.9f, 0.9f, 0.9f, alpha);
            bodyStyle.alignment = TextAnchor.UpperLeft;

            if (bgTex != null)
                Destroy(bgTex);
            bgTex = new Texture2D(1, 1);
            bgTex.SetPixel(0, 0, new Color(0.05f, 0.05f, 0.1f, 0.85f * alpha));
            bgTex.Apply();
            bgStyle.normal.background = bgTex;
        }

        private void OnDestroy()
        {
            if (bgTex != null)
                Destroy(bgTex);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position, new Vector3(0.3f, 0.3f, 0.3f));
        }
    }
}
