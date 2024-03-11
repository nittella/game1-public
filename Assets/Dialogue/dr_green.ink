INCLUDE globals.ink

Hello there! #speaker:Dr. Green #portrait:DialoguePanel_HoboBob #layout:left #audio:animal_crossing_mid
+ [Hello!]
    -> main

=== main ===
How are you feeling today?
+ [Happy]
    ~ playEmote("exclamation")
    That makes me feel <color=\#F8FF30>happy</color> as well! #portrait:DialoguePanel_HoboBob
+ [Sad]
    Oh, well that makes me <color=\#5B81FF>sad</color> too. #portrait:DialoguePanel_HoboBob
    
- Don't trust him, he's <b><color=\#FF1E35>not</color></b> a real doctor! #speaker:Ms. Yellow #portrait:DialoguePanel_Default #layout:right #audio:animal_crossing_high

~ playEmote("question")
Well, do you have any more questions? #speaker:Dr. Green #portrait:DialoguePanel_HoboBob #layout:left #audio:animal_crossing_mid
+ [Yes]
    -> main
+ [No]
    Goodbye then!
    ~ playEmote("exclamation")
    -> END