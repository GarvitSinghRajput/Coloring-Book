using System;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[RequireComponent(typeof(BookBase))]
public class AutoFlip : MonoBehaviour {
    public FlipMode Mode;
    public float PageFlipTime = 1;
    public float TimeBetweenPages = 1;
    public float DelayBeforeStarting = 0;
    public bool AutoStartFlip=true;
    public BookBase ControledBook;
    public int AnimationFramesCount = 40;
    bool isFlipping = false;

    [SerializeField] private Button backButtonToDisable;
    [SerializeField] private Button leftPageButtonToDisable;
    [SerializeField] private Button rightPageButtonToDisable;
    [SerializeField] private Button switchDrawingButtonToDisable;
    [SerializeField] private GameObject plusIconToDisable;

    [SerializeField] private bool dontTurnOnPlusIcon;

    public bool isMyStoryBook;
    
    public Button rightButton;

    public Button leftButton;
    // Use this for initialization

    private void OnEnable()
    {
        rightButton.onClick.AddListener(FlipRightPage);
        leftButton.onClick.AddListener(FlipLeftPage);
    }

    private void OnDisable()
    {
        rightButton.onClick.RemoveListener(FlipRightPage);
        leftButton.onClick.RemoveListener(FlipLeftPage);
    }

    void Start () {
        if (!ControledBook)
            ControledBook = GetComponent<BookBase>();
        if (AutoStartFlip)
            StartFlipping();
        ControledBook.OnFlip.AddListener(new UnityEngine.Events.UnityAction(PageFlipped));
	}
    void PageFlipped()
    {
        isFlipping = false;
        ToggleButtons(true);
        //backButtonToDisable.interactable = true;
        
    }
	public void StartFlipping()
    {
        StartCoroutine(FlipToEnd());
    }
    public void FlipRightPage()
    {
        
        if (isFlipping) return;
        if (isMyStoryBook)
        {
            if (ControledBook.currentPage + ControledBook.FlipPage > ControledBook.TotalPageCount) return;
        }
        else
        {
            if (ControledBook.currentPage >= ControledBook.TotalPageCount) return;
            
        }

        isFlipping = true;
        ToggleButtons(false);
        //backButtonToDisable.interactable = false;
        float frameTime = PageFlipTime / AnimationFramesCount;
        float xc = (ControledBook.EndBottomRight.x + ControledBook.EndBottomLeft.x) / 2;
        float xl = ((ControledBook.EndBottomRight.x - ControledBook.EndBottomLeft.x) / 2) * 0.9f;
        //float h =  ControledBook.Height * 0.5f;
        float h = Mathf.Abs(ControledBook.EndBottomRight.y) * 0.9f;
        float dx = (xl)*2 / AnimationFramesCount;
        StartCoroutine(FlipRTL(xc, xl, h, frameTime, dx));

    }
    public void FlipLeftPage()
    {
        if (isFlipping) return;
        if (ControledBook.currentPage  <= ControledBook.minimumPageCount) return;
        isFlipping = true;
        //backButtonToDisable.interactable = false;
        ToggleButtons(false);
        float frameTime = PageFlipTime / AnimationFramesCount;
        float xc = (ControledBook.EndBottomRight.x + ControledBook.EndBottomLeft.x) / 2;
        float xl = ((ControledBook.EndBottomRight.x - ControledBook.EndBottomLeft.x) / 2) * 0.9f;
        //float h =  ControledBook.Height * 0.5f;
        float h = Mathf.Abs(ControledBook.EndBottomRight.y) * 0.9f;
        float dx = (xl) * 2 / AnimationFramesCount;
        StartCoroutine(FlipLTR(xc, xl, h, frameTime, dx));
    }
    IEnumerator FlipToEnd()
    {
        yield return new WaitForSeconds(DelayBeforeStarting);
        float frameTime = PageFlipTime / AnimationFramesCount;
        float xc = (ControledBook.EndBottomRight.x + ControledBook.EndBottomLeft.x) / 2;
        float xl = ((ControledBook.EndBottomRight.x - ControledBook.EndBottomLeft.x) / 2)*0.9f;
        //float h =  ControledBook.Height * 0.5f;
        float h = Mathf.Abs(ControledBook.EndBottomRight.y)*0.9f;
        //y=-(h/(xl)^2)*(x-xc)^2          
        //               y         
        //               |          
        //               |          
        //               |          
        //_______________|_________________x         
        //              o|o             |
        //           o   |   o          |
        //         o     |     o        | h
        //        o      |      o       |
        //       o------xc-------o      -
        //               |<--xl-->
        //               |
        //               |
        float dx = (xl)*2 / AnimationFramesCount;
        switch (Mode)
        {
            case FlipMode.RightToLeft:
                while (ControledBook.currentPage < ControledBook.TotalPageCount)
                {
                    StartCoroutine(FlipRTL(xc, xl, h, frameTime, dx));
                    yield return new WaitForSeconds(TimeBetweenPages);
                }
                break;
            case FlipMode.LeftToRight:
                while (ControledBook.currentPage > 0)
                {
                    StartCoroutine(FlipLTR(xc, xl, h, frameTime, dx));
                    yield return new WaitForSeconds(TimeBetweenPages);
                }
                break;
        }
    }
    IEnumerator FlipRTL(float xc, float xl, float h, float frameTime, float dx)
    {
        float x = xc + xl;
        float y = (-h / (xl * xl)) * (x - xc) * (x - xc);

        ControledBook.DragRightPageToPoint(new Vector3(x, y, 0));
        for (int i = 0; i < AnimationFramesCount; i++)
        {
            y = (-h / (xl * xl)) * (x - xc) * (x - xc);
            ControledBook.UpdateBookRTLToPoint(new Vector3(x, y, 0));
            yield return new WaitForSeconds(frameTime);
            x -= dx;
        }
        ControledBook.ReleasePage();
    }
    IEnumerator FlipLTR(float xc, float xl, float h, float frameTime, float dx)
    {
        float x = xc - xl;
        float y = (-h / (xl * xl)) * (x - xc) * (x - xc);
        ControledBook.DragLeftPageToPoint(new Vector3(x, y, 0));
        for (int i = 0; i < AnimationFramesCount; i++)
        {
            y = (-h / (xl * xl)) * (x - xc) * (x - xc);
            ControledBook.UpdateBookLTRToPoint(new Vector3(x, y, 0));
            yield return new WaitForSeconds(frameTime);
            x += dx;
        }
        ControledBook.ReleasePage();
    }

    public void ToggleButtons(bool active)
    {
        backButtonToDisable.interactable = active;
        leftPageButtonToDisable.interactable = active;
        rightPageButtonToDisable.interactable = active;
        if(plusIconToDisable!=null && !dontTurnOnPlusIcon)
            plusIconToDisable.SetActive(active);
        if (switchDrawingButtonToDisable != null)
        {
            switchDrawingButtonToDisable.interactable = active;
        }
    }
}
