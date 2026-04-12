<?php 

    include("../dbconn.php");

  
    // 카테고리 [ 성경, 역사, 사자성어, 상식, 넌센스 등... ]

    // 성경 퀴즈 섹션
    // 창세기, 출애굽기 ...

    // 선생님은 한줄씩...
    // Text 형식으로
?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Document</title>
</head>
<body>
    <h1>성경 퀴즈 만들기</h1>

    <form method="post" action=""> 
        <label>문제<br><textarea></textarea></label>
        <br>
        <label>객관식문항1 <input type="text"></label>
        <br>
        <label>객관식문항2 <input type="text"></label>
        <br>
        <label>객관식문항3 <input type="text"></label>
        <br>
        <label>객관식문항4 <input type="text"></label>
        <br>
        <label>부가설명</br><textarea></textarea></label>
        <br>
        <input type="submit">
    </form>

</body>
</html>