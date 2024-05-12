INCLUDE globals.ink


<i>You see a dirty man with short beard. He smels badly. He has several checkered bags with him. He has a bottle with some liquid. <b>No doubds, he is a wandering merchant</b></i> #fname:Author #rname:- #portrait:DialoguePanel_Author
+ [Greetings, tired traveler!]
    -> normal_mode
    
===main===
Eh, what? Oh, look at ya! You look like me grandma's favourite curtain! #fname:Wandering Merchant #rname:Hobo Bob #portrait:DialoguePanel_HoboBob
+ [Magicio, the keeper of mysteries, at thy service.]
    -> traider_moans
+ [This beith my cloak of stars!]
    -> traider_moans
+ [*Say nothing*]
    -> traider_moans

===traider_moans===
Damn... the world's gone mad... 
This new fucking virus been bitin' folk left and right. Everybody's droppin' like flies. #fname:Wandering Merchant #rname:Hobo Bob #portrait:DialoguePanel_HoboBob
<i>Man takes a swig from his bottle<i> #fname:Author #rname:- #portrait:DialoguePanel_Author
And our fucking government is a bunch of fucking rascals, they are - robbin' people blind. That's all they are fucking doing. #fname:Wandering Merchant #rname:Hobo Bob #portrait:DialoguePanel_HoboBob
+ [Dost thou seek aid in these dire times?]
    -> quest
+ [Fear not, for the most eminent mage stands ready to lend thee assistance]
    -> quest
        
===quest===
Me, mate, I'm GOOD! I've got me ol' faithful medicine! #fname:Wandering Merchant #rname:Hobo Bob #portrait:DialoguePanel_HoboBob
<i>The man takes another swig from his bottle</i> #fname:Author #rname:- #portrait:DialoguePanel_Author
No bloody virus gonna mess with me, not when I got the spirit to fend it off! #fname:Wandering Merchant #rname:Hobo Bob #portrait:DialoguePanel_HoboBob
Speaking of spirits, lucky ol' Davy in the next borough owes me a bottle. Gambled it away in a game of cards. #fname:Wandering Merchant #rname:Hobo Bob #portrait:DialoguePanel_HoboBob
I need another drink, runt. Would you mind fetching it for me?  #fname:Wandering Merchant #rname:Hobo Bob #portrait:DialoguePanel_HoboBob

+ [Gladly shall I undertake this quest]
~takeQuest("bobs_drink")    
Thanks, bro  #fname:Wandering Merchant #rname:Hobo Bob #portrait:DialoguePanel_HoboBob
    -> normal_mode
    
===normal_mode===
<i>The man is staring at his hands</i> #fname:Author #rname:- #portrait:DialoguePanel_Author
+ [Hast thou treasures to exchange?]
    -> shop
+ [Farewell]
    -> END
    
===shop===
<i>Man slightly moves his dirty bags to you</i> #fname:Author #rname:- #portrait:DialoguePanel_Author
~openShop()
->END