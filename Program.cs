if(!Test.RunTest())
    return; 

Character player = CharacterCreator.CreatePlayer();
Character grunt = CharacterCreator.CreateGrunt();

UIManager UI = new UIManager();
TurnManager turnManager = new TurnManager(player, grunt, UI);
turnManager.gameloop();
