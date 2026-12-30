using Fusion;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Chip;

public class Client : NetworkBehaviour
{
    [SerializeField] private TMP_Text lifeText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private Host hostScript;
    [Space]
    [SerializeField] private Button hitButton;
    [SerializeField] private Button standButton;
    [SerializeField] private Button defaultChipButton;
    [SerializeField] private Button healChipButton;

    // PAUSE MENU
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resume;
    [SerializeField] private Button quit;

    private Controls controls;

    private ChangeDetector _changeDetector;
    private int playerNum;
    private int targetNum;
    private GameObject targetPlayer;

    [SerializeField] private LayerMask interactMask;
    void Awake()
    {
        controls = new Controls();
    } 

    void Start()
    {

        hitButton.onClick.AddListener(Hit);
        standButton.onClick.AddListener(Stand);
        
        defaultChipButton.onClick.AddListener(AddChipHurt);
        healChipButton.onClick.AddListener(AddChipHeal);

        resume.onClick.AddListener(ResumeGame);
        quit.onClick.AddListener(QuitLobby);
    }

    private void Pause(InputAction.CallbackContext context)
    {
        pausePanel.SetActive(!pausePanel.activeInHierarchy);
    }

    private void ResumeGame()
    {
        pausePanel.SetActive(false);
    }

    private async void QuitLobby()
    {
        Camera.main.transform.SetParent(null);
        if (Runner != null)
        {
            if (Object.HasStateAuthority)
                await Runner.Shutdown(destroyGameObject: false);
            else
                Runner.Disconnect(Runner.LocalPlayer);
        }

        Application.Quit();
    }


    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;

        if (Mouse.current.leftButton.wasPressedThisFrame && Physics.Raycast(ray, out hit, 20f, interactMask, QueryTriggerInteraction.UseGlobal))
        {
            GameObject hitObject = hit.transform.gameObject;
            Vector3 mouseWorldPosition = hit.point;
            Debug.Log("hit " + hit);
            Debug.DrawLine(ray.origin, hit.point, Color.green);
            if (hit.collider.gameObject.tag == "moveTo")
                {
                    Debug.Log("moving to " + hit.collider.gameObject.transform.position);
                    if (Runner.TryGetPlayerObject(Runner.LocalPlayer, out var playerObject) && playerObject != null)
                    {
                        if (playerObject.TryGetComponent<Player>(out Player playerScript))
                        {
                            Vector3 position = hitObject.transform.position + new Vector3(0, 0.2f, 0) - playerScript.forwardScaler * 0.1f;
                            playerScript.Move(position, hitObject.transform.rotation, false);
                        }
                    }
                }
            if (hit.collider.gameObject.TryGetComponent<Player>(out Player _player))
            {
                if (hit.collider.gameObject.TryGetComponent<OutlineToggle>(out OutlineToggle _outlineToggle))
                {
                    if (targetPlayer != null) targetPlayer.GetComponent<OutlineToggle>().DisableOutline();
                    targetPlayer = hit.collider.gameObject;
                    targetNum = _player.playerNum;
                    Debug.Log(targetNum);
                    _outlineToggle.EnableOutline();
                }
            }
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction.normalized * 20f, Color.red);
        }
    }

    void Hit()
    {
        hostScript.RPC_SendCommand(Runner.LocalPlayer, "hit");
    }
    void Stand()
    {
        hostScript.RPC_SendCommand(Runner.LocalPlayer, "stand");
    }
    void AddChipHurt()
    {
        if (Runner == null)
        {
            Debug.LogError("Runner is null! The object might not be properly spawned or connected to the network session.");
            return;
        }
        hostScript.RPC_SendCommand(Runner.LocalPlayer, "addChip", ChipType.Hurt, ChipState.InPlay, targetNum);
    }
    void AddChipHeal()
    {
        if (Runner == null)
        {
            Debug.LogError("Runner is null! The object might not be properly spawned or connected to the network session.");
            return;
        }
        hostScript.RPC_SendCommand(Runner.LocalPlayer, "addChip", ChipType.Heal, ChipState.InPlay, playerNum);
    }

    public override void Spawned()
    {
        playerNum = Runner.LocalPlayer.PlayerId - 1;

        if (hostScript != null)
        {
            _changeDetector = hostScript.GetChangeDetector(ChangeDetector.Source.SimulationState);
            UpdateLifeUI();
            UpdateBetUI();
        }
        else
        {
            Debug.LogError("HostScript is missing on Client script!", this);
        }
    }
    public override void Render()
    {
        if (hostScript == null || _changeDetector == null) return;

        foreach (var change in _changeDetector.DetectChanges(hostScript))
        {
            if (change == nameof(Host.life))
            {
                UpdateLifeUI();
            }
            
            if (change == nameof(Host.bets))
            {
                UpdateBetUI();
            }
        }
    }

    private void UpdateLifeUI()
    {
        if (lifeText != null && hostScript != null && hostScript.life.Count > 0)
        {
            lifeText.text = hostScript.life[playerNum].ToString();
        }
    }

    private void UpdateBetUI()
    {
        if (betText != null && hostScript != null && hostScript.bets.Count > 0)
        {
            string text = hostScript.bets[playerNum].ToString();
            if (text == "0")
                betText.text = "";
            else
                betText.text = hostScript.bets[playerNum].ToString();
        }
    }

    // CATCHING LOGS
    void OnEnable()
    {
        controls.Enable();
        controls.Player.Pause.started += Pause;
    }

    void OnDisable()
    {
        controls.Player.Pause.started -= Pause;
        controls.Disable();
    }
}