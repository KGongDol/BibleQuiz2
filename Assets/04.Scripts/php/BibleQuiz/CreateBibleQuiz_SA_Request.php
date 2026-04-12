<?php 
    include("../dbconn.php");

    // 1. 카테고리
    $category = $_POST['Input_Category']; 

    // 2. 섹션
    $section = $_POST['Input_Section'];

    // 3. 문제
    $quiz = $_POST['Input_Quiz'];

    // 4. 더미
    $dummyStr = $_POST['Input_Dummy'];
    
    // 5. 정답
    $answer = $_POST['Input_Answer'];
    $answer = trim($answer);
    // 6. 난이도
    $level = $_POST['Input_Level'];

    // 7. 부가설명
    $addDscp = $_POST['Input_AddDscp'];

    // 8. 레퍼런스
    $reference = $_POST['Input_reference'];

    $sql = "INSERT INTO BG_QuizSA SET category    = '$category', 
                                    section     = '$section', 
                                    quiz        = '$quiz', 
                                    dummy       = '$dummyStr',
                                    level       = '$level',
                                    answer      = '$answer',
                                    addDscp     = '$addDscp',
                                    reference   = '$reference' ";

    $result = mysqli_query($con, $sql);

    if($result)
    {
        echo("CreateBibleQuiz_SA_RequestSuccess");
    }
    else
    {
        echo("Fail");
    }

    mysqli_close($con);

?>