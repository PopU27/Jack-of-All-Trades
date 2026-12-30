using UnityEngine;
using UnityEngine.UI;
using Discord.Sdk;
using DClient = Discord.Sdk.Client;
using TMPro;
using Fusion;

public class DiscordManager : NetworkBehaviour
{
    [SerializeField] 
    private ulong clientId;
    
    [SerializeField]
    private Button loginButton; 
    
    [SerializeField] 
    private TMP_Text statusText;
    
    private DClient client;
    private string codeVerifier;
    private bool isClientConnected = false;

    void Start()
    {
        client = new DClient();

        client.RegisterLaunchCommand(clientId, "Jack-of-All-Trades://");

        client.AddLogCallback(OnLog, LoggingSeverity.Error);
        client.SetStatusChangedCallback(OnStatusChanged);

        client.SetActivityJoinCallback(OnDiscordInviteAccepted);

        if (loginButton != null)
        {
            loginButton.onClick.AddListener(StartOAuthFlow);
        }
        else
        {
            Debug.LogError("Login button reference is missing!");
        }

        if (statusText != null)
        {
            statusText.text = "Ready to login";
        }

        client.SetApplicationId(clientId);
    }

    private void OnLog(string message, LoggingSeverity severity)
    {
        Debug.Log($"Log: {severity} - {message}");
    }

   private void OnStatusChanged(DClient.Status status, DClient.Error error, int errorCode)
    {
        Debug.Log($"Status changed: {status}, Error: {error}, Code: {errorCode}");
        if (statusText != null) statusText.text = status.ToString();

        if (errorCode == 4001) 
        {
            Debug.LogWarning("Discord session unauthorized or expired.");
            return; 
        }

        if (error != DClient.Error.None)
        {
            Debug.LogError($"Error: {error}, code: {errorCode}");
        }

        if (status == DClient.Status.Ready)
        {
            isClientConnected = true;
            ClientReady();
        }
    }

    private void StartOAuthFlow() 
    {
        if (Runner == null || !Runner.IsRunning) 
        {
            Debug.LogWarning("Photon Fusion Runner must be running before attempting lobby presence.");
        }

        var authorizationVerifier = client.CreateAuthorizationCodeVerifier();
        codeVerifier = authorizationVerifier.Verifier();

        var args = new AuthorizationArgs();
        args.SetClientId(clientId);
        args.SetScopes(DClient.GetDefaultPresenceScopes());
        args.SetCodeChallenge(authorizationVerifier.Challenge());
        client.Authorize(args, OnAuthorizeResult); 
    }

    private void OnAuthorizeResult(ClientResult result, string code, string redirectUri) 
    {
        if (!result.Successful()) 
        {
            Debug.LogError($"Authorization failed: {result.Error()}");
            return;
        }
    }

    private void OnRetrieveTokenFailed() 
    { 
        if (statusText != null) statusText.text = "Failed to retrieve token!"; 
    }

    public void SetupInitialPresence()
    {
        if (!isClientConnected) return;

        Activity activity = new Activity();
        ActivityAssets assets = new ActivityAssets();

        assets.SetLargeImage("jack_of_all_trades_logo");
        assets.SetLargeText("Main Menu");
        assets.SetInviteCoverImage("jack_of_all_trades_invite");
        activity.SetAssets(assets);

        activity.SetName("Jack of All Trades");
        activity.SetType(ActivityTypes.Playing);
        activity.SetDetails("Perusing the Menu");
        activity.SetState("All alone :(");

        ActivityButton downloadButton = new ActivityButton();
        downloadButton.SetLabel("Download 27Launcher on Github");
        downloadButton.SetUrl("https://github.com/PopU27/27Launcher/releases/latest/");
        activity.AddButton(downloadButton);

        activity.SetStatusDisplayType(StatusDisplayTypes.Details);
        activity.SetSupportedPlatforms(ActivityGamePlatforms.Desktop);

        UpdatePresencePayload(activity);
    }

    private void Update()
    {
        //if (Runner != null && Runner.IsRunning && Runner.SessionInfo.IsValid)
        //{
        //    UpdatePresenceWithPhotonSession();
        //}
    }

    private void ClientReady()
    {
        if (Runner != null && Runner.IsRunning && Runner.SessionInfo.IsValid)
        {
            UpdatePresenceWithPhotonSession();
        }
        else
        {
            SetupInitialPresence();
        }
    }

    public void UpdatePresenceWithPhotonSession()
    {
        if (!isClientConnected || Runner == null || !Runner.SessionInfo.IsValid || !Runner.IsRunning) return;

        Activity activity = new Activity();
        ActivityAssets assets = new ActivityAssets();

        assets.SetLargeImage("jack_of_all_trades_logo");
        assets.SetLargeText("In Game");
        assets.SetInviteCoverImage("jack_of_all_trades_invite");
        activity.SetAssets(assets);

        activity.SetName("Jack of All Trades");
        activity.SetType(ActivityTypes.Playing);
        activity.SetDetails("Playing");
        activity.SetState("Hopefully Winning");

        ActivityButton downloadButton = new ActivityButton();
        downloadButton.SetLabel("Download 27Launcher on Github");
        downloadButton.SetUrl("https://github.com/PopU27/27Launcher/releases/latest/");
        activity.AddButton(downloadButton);

        activity.SetStatusDisplayType(StatusDisplayTypes.Details);

        ActivityParty party = new ActivityParty();
        party.SetId(Runner.SessionInfo.Name);
        party.SetCurrentSize(Runner.SessionInfo.PlayerCount);
        party.SetMaxSize(Runner.SessionInfo.MaxPlayers);
        activity.SetParty(party);

        ActivitySecrets secrets = new ActivitySecrets();
        secrets.SetJoin($"{Runner.SessionInfo.Region}:{Runner.SessionInfo.Name}");
        activity.SetSecrets(secrets);
        
        activity.SetSupportedPlatforms(ActivityGamePlatforms.Desktop);

        UpdatePresencePayload(activity);
    }

    private void UpdatePresencePayload(Activity activity)
    {
        client.UpdateRichPresence(activity, (ClientResult result) => {
            if (result.Successful()) {
                Debug.Log("Rich presence updated successfully!");
            } else {
                Debug.LogError($"Failed to update rich presence: {result.Error()}");
            }
        });
    }

    private void OnDiscordInviteAccepted(string secret)
    {
        Debug.Log($"Discord Invite Accepted! Secret payload received: {secret}");
        
        string[] connectionParts = secret.Split(':');
        if(connectionParts.Length >= 2)
        {
            string region = connectionParts[0];
            string roomName = connectionParts[1];
            Runner.gameObject.GetComponent<NetRunner>().JoinClicked(roomName);
        }
    }

}