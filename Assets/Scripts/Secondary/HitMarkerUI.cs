// using UnityEngine;
// using UnityEngine.UI;

// public class HitMarkerUI : MonoBehaviour
// {
//     [SerializeField] private CanvasGroup group;
//     [SerializeField] private float showTime = 0.06f;
//     [SerializeField] private float fadeTime = 0.10f;

//     private float timer;
//     private bool playing;

//     private void Awake()
//     {
//         if (group == null) group = gameObject.AddComponent<CanvasGroup>();
//         group.alpha = 0f;
//         gameObject.SetActive(true); // keep it active, we control alpha
//     }

//     private void Update()
//     {
//         if (!playing) return;

//         // Use unscaled time so UI feels responsive even in slow-mo.
//         timer += Time.unscaledDeltaTime;

//         if (timer <= showTime)
//         {
//             group.alpha = 1f;
//         }
//         else
//         {
//             float t = Mathf.InverseLerp(showTime, showTime + fadeTime, timer);
//             group.alpha = Mathf.Lerp(1f, 0f, t);

//             if (timer >= showTime + fadeTime)
//             {
//                 playing = false;
//                 group.alpha = 0f;
//             }
//         }
//     }

//     public void Play()
//     {
//         timer = 0f;
//         playing = true;
//         group.alpha = 1f;
//     }
// }
