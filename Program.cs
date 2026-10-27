if(!Test.RunTest())
    return; 

Character player = CharacterCreator.CreatePlayer();
Character grunt1 = CharacterCreator.CreateGrunt();
Character grunt2 = CharacterCreator.CreateGrunt();

UIManager UI = new UIManager();
TurnManager turnManager = new TurnManager(player,[grunt1, grunt2], UI);
turnManager.gameloop();
