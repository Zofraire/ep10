=============================================
  CYBER SECURITY GAME - ASSET PLACEMENT GUIDE
=============================================

This game uses placeholder colors and text labels. Replace them with your final assets as follows:

SPRITES (Place in Assets/Resources/Sprites/):
---------------------------------------------
- leaf_empty.png       → Grey leaf icon for incomplete levels
- leaf_filled.png      → Green leaf icon for completed levels
- star_empty.png       → Grey star for win popup
- star_filled.png      → Gold star for win popup
- ji_avatar.png        → Ji character avatar (instruction box)
- background.png       → Main game background

Level 4 - CAPTCHA Images (Place in Assets/Resources/Sprites/Captcha/):
----------------------------------------------------------------------
- computer_1.png through computer_4.png   → Computer images
- car.png, house.png, flower.png, tree.png → Non-computer distractor images

Level 5 - Puzzle Pieces (Place in Assets/Resources/Sprites/Puzzle/):
--------------------------------------------------------------------
- puzzle_piece_1.png   → Digital privacy scene piece 1
- puzzle_piece_2.png   → Digital privacy scene piece 2
- puzzle_piece_3.png   → Digital privacy scene piece 3
- puzzle_complete.png  → Complete puzzle reference image

Level 6 - Shapes (Place in Assets/Resources/Sprites/Shapes/):
-------------------------------------------------------------
- circle.png           → Circle shape button
- square.png           → Square shape button
- triangle.png         → Triangle shape button

AUDIO (Place in Assets/Resources/Audio/):
-----------------------------------------
- slogan_level1.mp3    → "Хүчтэй нууц үг бол аюулгүй байдлын үндэс!"
- slogan_level2.mp3    → "Хортой хүмүүсийг блоклож мэдэгдээрэй!"
- slogan_level3.mp3    → "Хувийн мэдээллээ хамгаалаарай!"
- slogan_level4.mp3    → "Робот биш гэдгээ баталгаажуулаарай!"
- slogan_level5.mp3    → "Дижитал нууцлалаа хамгаалаарай!"
- slogan_level6.mp3    → "Дарааллыг сайн санаарай!"

To assign audio clips:
1. Place audio files in the folder above
2. Select the AudioManager GameObject in the scene
3. Drag audio clips to the "Slogans" array slots

FONTS:
------
The game uses Unity's built-in legacy font. For Mongolian text support,
add a custom font (e.g., Noto Sans Mongolian) and update UIFactory.CreateText()
to use: Resources.Load<Font>("YourFontName") instead of the built-in font.
