using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;

public class StarObj : MonoBehaviour
{
    public int id;
    [SerializeField] private Animator animator;
    [SerializeField] private Button btn;
    [HideInInspector] public RatePopup popup;

    public StarState StarAnim
    {
        set
        {
            switch (value)
            {
                case StarState.None:
                    animator.Play("star_idle");
                    break;
                case StarState.Blinking:
                    animator.Play("star_blinking");
                    break;
                case StarState.Hide:
                    animator.Play("star_hide");
                    break;
            }
        }
    }

    public void Init()
    {
        btn.onClick.AddListener(() =>
        {
            popup.OnStarClick(id);
        });
    }

    public enum StarState
    {
        None,
        Blinking,
        Hide
    }

}


