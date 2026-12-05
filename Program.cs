if(!Test.RunTest())
    return; 

Character player = CharacterCreator.CreatePlayer();
Character grunt1 = CharacterCreator.CreateGrunt();
Character grunt2 = CharacterCreator.CreateGrunt();
Character grunt3 = CharacterCreator.CreateGrunt();

TurnManager turnManager = new TurnManager(player,[grunt1, grunt2, grunt3], new UIManager(player, [grunt1, grunt2, grunt3]), new());
turnManager.gameloop();
