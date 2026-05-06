using System.Collections;
public class GameManager : MonoBehaviour
{
    public PlayerController player1;
    public PlayerController player2;
    public TextMeshProUGUI diceResultText;
    public TextMeshProUGUI turnText;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI winText;
    public Button bottonSafeRoll; 
    public Button bottonRiskRoll;  
    public GameObject winPanel;
    public GameObject itemPickerPanel;
    public Button bottonPickItem1;
    public Button bottonPickItem2;
    public TextMeshProUGUI pickItem1Label;
    public TextMeshProUGUI pickItem2Label;
    public Button bottonSmokeBomb;
    public Button bottonKatana;
    public Button bottonGrapple;
    public Button bottonDash;
    public Button bottonCaltrop;
    public Button bottonTripwire;
    public GameObject caughtBanner;
    public TextMeshProUGUI caughtBannerText;
    public Button bottonTakeHit;
    private int currentPlayer = 1;
    private bool isMoving = false;
    private bool isCaught = false;
    private string caughtBy = "";
    private string selectedEscape = "";
    private PlayerController caughtPlayer = null;
    private PlayerController GetUITargetPlayer()
    {
        if (isCaught && caughtPlayer != null) return caughtPlayer;
        return currentPlayer == 1 ? player1 : player2;
    }
    private Color activeColor   = Color.white;
    void Start()
    {
        player1.MoveToTile(0);
        player2.MoveToTile(0);
        player1.inventory.Clear();
        player2.inventory.Clear();
        player1.AddItem(
            ItemSystem.instance.GetRandomStartItem());
        player1.AddItem(
            ItemSystem.instance.GetRandomStartTrap());
        player2.AddItem(
            ItemSystem.instance.GetRandomStartItem());
        player2.AddItem(
            ItemSystem.instance.GetRandomStartTrap());
        winPanel.SetActive(false);
        if (caughtBanner != null) caughtBanner.SetActive(false);
        if (itemPickerPanel != null) itemPickerPanel.SetActive(false);
        UpdateTurnText();
        UpdateItemButtons();
        UpdateStatusText();
    }
    public void OnSafeRollClicked()
    {
        DoRoll(1, 5); 
    }
    public void OnRiskRollClicked()
    {
        DoRoll(3, 7);
    }
    void DoRoll(int minInclusive, int maxExclusive)
    {
        if (isMoving || isCaught) return;

        PlayerController activePlayer =
            currentPlayer == 1 ? player1 : player2;

        if (activePlayer.skipNextTurn)
        {
            activePlayer.skipNextTurn = false;
            diceResultText.text = "Player " + currentPlayer +
                "is trapped! Turn skipped.";
            SwitchPlayer();
            return;
        }
        int roll = Random.Range(minInclusive, maxExclusive);
        string mode = (minInclusive == 1) ? "SAFE" : "RISK";
        diceResultText.text = mode + "roll: " + roll;
        StartCoroutine(TakeTurn(roll));
    }
    void SetRollButtonsInteractable(bool enabled)
    {
        if (bottonSafeRoll != null) bottonSafeRoll.interactable = enabled;
        if (bottonRiskRoll != null) bottonRiskRoll.interactable = enabled;
    }
    public void OnUseSmokeBomb()
    { 
        TryUseItem("Smoke Bomb"); 
    }
    public void OnUseKatana()     
    { 
        TryUseItem("Katana Strike"); 
    }
    public void OnUseGrapple()    
    { 
        TryUseItem("Grappling Hook"); 
    }
    public void OnUseDash()       
    { 
        TryUseItem("Shinobi Dash"); 
    }
    public void OnUseCaltrop()    
    { 
        TryUseItem("Caltrop"); 
    }
    public void OnUseTripwire()   
    { 
        TryUseItem("Tripwire"); 
    }
    public void OnTakeHit()
    {
        if (!isCaught) return;
        selectedEscape = "TakeHit";
    }
    void TryUseItem(string itemName)
    {
        PlayerController activePlayer = GetUITargetPlayer();
        if (!activePlayer.HasItem(itemName)) return;
        if (isCaught)
        {
            if (!ItemSystem.IsEscapeItem(itemName)) return;
            selectedEscape = itemName;
            return;
        }
        if (isMoving) return;

        PlayerController opponent =
            activePlayer == player1 ? player2 : player1;
        StartCoroutine(UseItemOutsideCombat(
            activePlayer, opponent, itemName));
    }
    IEnumerator UseItemOutsideCombat(
        PlayerController player,
        PlayerController opponent,
        string itemName)
    {
        if (ItemSystem.IsEscapeItem(itemName))
        {
            diceResultText.text =
                itemName + " can only be used when caught!";
            yield break;
        }
        isMoving = true;
        SetRollButtonsInteractable(false);
        player.RemoveItem(itemName);
        if (itemName == "Caltrop")
        {
            TrapManager.instance.PlaceTrap(
                player.currentTile, "Caltrop", player);
            diceResultText.text =
                "TRAP: Caltrop placed on Tile " +
                player.currentTile + "!";
            StartCoroutine(FlashTile(
                player.currentTile,
                new Color(1f, 0.5f, 0f)));
        }
        else if (itemName == "Tripwire")
        {
            TrapManager.instance.PlaceTrap(
                player.currentTile, "Tripwire", player);
            diceResultText.text =
                "TRAP: Tripwire placed on Tile " +
                player.currentTile + "!";
            StartCoroutine(FlashTile(
                player.currentTile,
                new Color(0.6f, 0.2f, 0.8f)));
        }
        yield return new WaitForSeconds(1f);
        UpdateItemButtons();
        UpdateStatusText();
        isMoving = false;
        SetRollButtonsInteractable(true);
    }
    IEnumerator FlashTile(int tileIndex, Color flashColor)
    {
        GameObject[] allTiles =
            GameObject.FindGameObjectsWithTag("Tile");
        Vector3 tilePos = GameTiles.tilePositions[tileIndex];
        foreach (GameObject tile in allTiles)
        {
            if (Vector3.Distance(
                tile.transform.position, tilePos) < 0.1f)
            {
                SpriteRenderer sr =
                    tile.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    Color original = sr.color;
                    sr.color = flashColor;
                    yield return new WaitForSeconds(0.5f);
                    sr.color = original;
                }
            }
        }
    }
    void UpdateItemButtons()
    {
        PlayerController activePlayer = GetUITargetPlayer();
        SetButtonState(bottonSmokeBomb, "Smoke Bomb",     activePlayer);
        SetButtonState(bottonKatana,    "Katana Strike",  activePlayer);
        SetButtonState(bottonGrapple,   "Grappling Hook", activePlayer);
        SetButtonState(bottonDash,      "Shinobi Dash",   activePlayer);
        SetButtonState(bottonCaltrop,   "Caltrop",        activePlayer);
        SetButtonState(bottonTripwire,  "Tripwire",       activePlayer);
    }
    void SetButtonState(
        Button botton, string itemName, PlayerController player)
    {
        if (botton == null) return;
        int qty = player.CountItem(itemName);
        bool owned = qty > 0;
        bool isEscape = ItemSystem.IsEscapeItem(itemName);
        bool clickable = owned;
        if (isEscape && !isCaught) clickable = false;
        if (!isEscape && isCaught) clickable = false;
        botton.interactable = clickable;
        Image img = botton.GetComponent<Image>();
        if (img != null)
            img.color = owned ? activeColor : inactiveColor;

        Transform qtyChild = botton.transform.Find("QtyText");
        if (qtyChild != null)
        {
            TextMeshProUGUI qtyText =
                qtyChild.GetComponent<TextMeshProUGUI>();
            if (qtyText != null)
                qtyText.text = "QTY: " + qty;
        }
    }
    IEnumerator DisableNearestGuard(int playerTile)
    {
        Guard[] allGuards = FindObjectsByType<Guard>
            (FindObjectsSortMode.None);
        Guard nearest = null;
        int closestDistance = 999;
        foreach (Guard guard in allGuards)
        {
            int distance = Mathf.Abs(
                guard.GetCurrentTile() - playerTile);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearest = guard;
            }
        }
        if (nearest != null)
        {
            nearest.gameObject.SetActive(false);
            yield return new WaitForSeconds(10f);
            nearest.gameObject.SetActive(true);
            diceResultText.text = "Guard returns to patrol!";
        }
    }
    IEnumerator TakeTurn(int roll)
    {
        isMoving = true;
        SetRollButtonsInteractable(false);
        PlayerController activePlayer =
            currentPlayer == 1 ? player1 : player2;
        for (int i = 0; i < roll; i++)
        {
            if (activePlayer.currentTile < 53)
            {
                activePlayer.currentTile++;
                activePlayer.SetPositionForTile(
                    activePlayer.currentTile);
                yield return new WaitForSeconds(0.3f);
            }
        }
        if (activePlayer.currentTile >= 53)
        {
            ShowWinScreen(currentPlayer);
            isMoving = false;
            yield break;
        }
        yield return StartCoroutine(CheckTrap(activePlayer));
        yield return StartCoroutine(ApplyTileEffect(activePlayer));
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(
            CheckGuardCollision(activePlayer));
        UpdateItemButtons();
        UpdateStatusText();
        SwitchPlayer();
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(
            CheckGuardCollision(player1));
        yield return StartCoroutine(
            CheckGuardCollision(player2));
        UpdateItemButtons();
        UpdateStatusText();
        isMoving = false;
        SetRollButtonsInteractable(true);
    }
    IEnumerator CheckTrap(PlayerController player)
    {
        int tile = player.currentTile;
        if (!TrapManager.instance.HasTrap(tile)) yield break;

        string trapType = TrapManager.instance.GetTrapType(tile);
        string playerName = player == player1 ?
            "Player 1" : "Player 2";
        int escapeCount = 0;
        foreach (string it in player.inventory)
            if (ItemSystem.IsEscapeItem(it)) escapeCount++;
        if (escapeCount == 0)
        {
            yield return StartCoroutine(
                ApplyTrapEffect(player, trapType));
            yield break;
        }
        ShowCaughtBanner(player,
            playerName + " stepped on " + trapType +
            "!\nUse escape item or take the hit?",
            "Trap");
        UpdateItemButtons();
        while (selectedEscape == "")
            yield return null;
        string choice = selectedEscape;
        HideCaughtBanner();

        if (choice == "TakeHit")
        {
            yield return StartCoroutine(
                ApplyTrapEffect(player, trapType));
        }
        else
        {
            player.RemoveItem(choice);
            TrapManager.instance.RemoveTrap(tile);
            diceResultText.text = "** " + choice.ToUpper() +
                " ** Avoided the " + trapType + "!";
            yield return new WaitForSeconds(1f);
        }
    }
    IEnumerator ApplyTrapEffect(
        PlayerController player, string trapType)
    {
        TrapManager.instance.RemoveTrap(player.currentTile);

        if (trapType == "Caltrop")
        {
            player.skipNextTurn = true;
            diceResultText.text =
                "TRAP: Hit Caltrop! Turn skipped!";
            yield return new WaitForSeconds(1.5f);
        }
        else if (trapType == "Tripwire")
        {
            int newTile = Mathf.Max(0, player.currentTile - 3);
            player.currentTile = newTile;
            player.SetPositionForTile(newTile);
            diceResultText.text =
                "TRAP: Hit Tripwire! Knocked back to Tile "
                + newTile + "!";
            yield return new WaitForSeconds(1.5f);
        }
    }
    IEnumerator CheckGuardCollision(PlayerController player)
    {
        int tile = player.currentTile;
        string playerName = player == player1 ?
            "Player 1" : "Player 2";
        if (CollisionChecker.instance.IsSafeTile(tile))
            yield break;
        if (!CollisionChecker.instance.IsGuardOnTile(tile))
            yield break;
        StartCoroutine(FlashTile(tile, Color.red));
        diceResultText.text =
            "!! " + playerName + " - GUARD SPOTTED !!";
        yield return new WaitForSeconds(1f);
        int escapeCount = 0;
        foreach (string it in player.inventory)
            if (ItemSystem.IsEscapeItem(it)) escapeCount++;

        if (escapeCount == 0)
        {
            diceResultText.text =
                "!! " + playerName +
                " has no escape items - CAUGHT !!";
            yield return new WaitForSeconds(1f);
            SendPlayerBack(player, playerName);
            yield return new WaitForSeconds(1f);
            yield break;
        }
        ShowCaughtBanner(player,
            playerName + " caught by guard!\nPick an escape item.",
            "Guard");
        UpdateItemButtons();
        while (selectedEscape == "")
            yield return null;

        string choice = selectedEscape;
        HideCaughtBanner();
        if (choice == "TakeHit")
        {
            SendPlayerBack(player, playerName);
            yield return new WaitForSeconds(1f);
            yield break;
        }

        yield return StartCoroutine(
            UseItemToEscape(player, choice));
    }
    void ShowCaughtBanner(
        PlayerController player, string text, string source)
    {
        isCaught = true;
        caughtBy = source;
        caughtPlayer = player;
        selectedEscape = "";
        if (caughtBanner != null) caughtBanner.SetActive(true);
        if (caughtBannerText != null) caughtBannerText.text = text;
        if (bottonTakeHit != null)
            btnTakeHit.gameObject.SetActive(source == "Trap");
    }
    void HideCaughtBanner()
    {
        isCaught = false;
        caughtBy = "";
        caughtPlayer = null;
        if (caughtBanner != null) caughtBanner.SetActive(false);
        if (bottonTakeHit != null)
            bottonTakeHit.gameObject.SetActive(false);
        UpdateItemButtons();
    }
    IEnumerator UseItemToEscape(
        PlayerController player, string itemName)
    {
        PlayerController opponent =
            player == player1 ? player2 : player1;
        player.RemoveItem(itemName);
        bool playerMoved = false;
        if (itemName == "Smoke Bomb")
        {
            diceResultText.text =
                "SMOKE: Bomb used - Escaped!";
            yield return new WaitForSeconds(1f);
            if (player.currentTile > 0)
            {
                player.currentTile--;
                player.SetPositionForTile(player.currentTile);
                UpdateStatusText();
                diceResultText.text =
                    "SMOKE: Moved back to Tile "
                    + player.currentTile + "!";
                playerMoved = true;
            }
        }
        else if (itemName == "Shinobi Dash")
        {
            int newTile = Mathf.Min(53,
                player.currentTile + 3);
            player.MoveToTile(newTile);
            UpdateStatusText();
            diceResultText.text =
                "DASH: Escaped to Tile "
                + newTile + "!";
            playerMoved = true;
        }
        else if (itemName == "Grappling Hook")
        {
            int newTile = Mathf.Max(0,
                opponent.currentTile - 3);
            opponent.MoveToTile(newTile);
            if (player.currentTile > 0)
            {
                player.currentTile--;
                player.SetPositionForTile(player.currentTile);
                playerMoved = true;
            }
            UpdateStatusText();
            diceResultText.text =
                "HOOK: Escaped! Opponent to Tile "
                + newTile + "!";
        }
        else if (itemName == "Katana Strike")
        {
            int strikeRoll = Random.Range(1, 7);
            diceResultText.text =
                "KATANA: Strike roll: " + strikeRoll;
            yield return new WaitForSeconds(1f);

            if (strikeRoll >= 4)
            {
                diceResultText.text =
                    "KATANA: SUCCESS! Guard removed!";
                StartCoroutine(DisableNearestGuard(
                    player.currentTile));
            }
            else
            {
                diceResultText.text =
                    "KATANA: FAILED! Caught!";
                yield return new WaitForSeconds(1f);
                SendPlayerBack(player,
                    player == player1 ?
                    "Player 1" : "Player 2");
            }
        }
        yield return new WaitForSeconds(1f);
        if (playerMoved)
        {
            yield return StartCoroutine(ApplyTileEffect(player));
        }
        UpdateItemButtons();
    }
    void SendPlayerBack(
        PlayerController player, string playerName)
    {
        TrapManager.instance.RemoveAllTrapsByOwner(player);
        player.MoveToTile(0);
        player.inventory.Clear();
        player.AddItem(
            ItemSystem.instance.GetRandomStartItem());
        player.AddItem(
            ItemSystem.instance.GetRandomStartTrap());
        UpdateStatusText();
        diceResultText.text = playerName +
            " sent back to Tile 0 with new items!";
    }
    IEnumerator ApplyTileEffect(PlayerController player)
    {
        int tile = player.currentTile;
        if (!CollisionChecker.instance.IsItemTile(tile))
            yield break;
        string[] choices =
            ItemSystem.instance.GetTwoRandomItemChoices();
        ShowItemPicker(choices[0], choices[1]);
        while (pickedItem == "")
            yield return null;
        string chosen = pickedItem;
        HideItemPicker();
        player.AddItem(chosen);
        diceResultText.text =
            "ITEM Got: " + chosen + "!";
        UpdateItemButtons();
        yield return new WaitForSeconds(0.6f);
    }
    private string pickedItem = "";
    private string pickerOption1 = "";
    private string pickerOption2 = "";
    void ShowItemPicker(string opt1, string opt2)
    {
        pickerOption1 = opt1;
        pickerOption2 = opt2;
        pickedItem = "";
        if (itemPickerPanel != null) itemPickerPanel.SetActive(true);
        if (pickItem1Label != null) pickItem1Label.text = opt1;
        if (pickItem2Label != null) pickItem2Label.text = opt2;
    }
    void HideItemPicker()
    {
        pickedItem = "";
        pickerOption1 = "";
        pickerOption2 = "";
        if (itemPickerPanel != null) itemPickerPanel.SetActive(false);
    }
    public void OnPickItem1()
    {
        if (pickerOption1 != "") pickedItem = pickerOption1;
    }
    public void OnPickItem2()
    {
        if (pickerOption2 != "") pickedItem = pickerOption2;
    }
    void SwitchPlayer()
    {
        if (currentPlayer == 1)
        {
            currentPlayer = 2;
            UpdateTurnText();
        }
        else
        {
            currentPlayer = 1;
            UpdateTurnText();
            GuardManager.instance.MoveAllGuards();
        }
    }

    void ShowWinScreen(int winner)
    {
        TrapManager.instance.ClearAll();

        winPanel.SetActive(true);
        winText.text = "PLAYER " + winner + " WINS!";
        SetRollButtonsInteractable(false);
        turnText.text = "Game Over!";
        diceResultText.text = "Player " + winner +
            " reached the exit!";
        Debug.Log("Player " + winner + " wins!");
    }
    public void OnRestartButtonClicked()
    {
        winPanel.SetActive(false);
        if (caughtBanner != null) caughtBanner.SetActive(false);
        if (itemPickerPanel != null) itemPickerPanel.SetActive(false);
        TrapManager.instance.ClearAll();
        GuardManager.instance.ResetRoundCounter();
        GuardManager.instance.ResetAllGuards();
        player1.MoveToTile(0);
        player2.MoveToTile(0);
        player1.inventory.Clear();
        player2.inventory.Clear();
        player1.AddItem(
            ItemSystem.instance.GetRandomStartItem());
        player1.AddItem(
            ItemSystem.instance.GetRandomStartTrap());
        player2.AddItem(
            ItemSystem.instance.GetRandomStartItem());
        player2.AddItem(
            ItemSystem.instance.GetRandomStartTrap());
        player1.skipNextTurn = false;
        player2.skipNextTurn = false;
        currentPlayer = 1;
        isMoving = false;
        isCaught = false;
        selectedEscape = "";
        SetRollButtonsInteractable(true);
        UpdateTurnText();
        UpdateItemButtons();
        UpdateStatusText();
        diceResultText.text = "Game restarted - Good luck!";
    }
    void UpdateTurnText()
    {
        turnText.text = "Player " + currentPlayer + "'s Turn";
        UpdateItemButtons();
    }
    void UpdateStatusText()
    {
        statusText.text = "P1: Tile " + player1.currentTile +
            " | P2: Tile " + player2.currentTile;
    }
}