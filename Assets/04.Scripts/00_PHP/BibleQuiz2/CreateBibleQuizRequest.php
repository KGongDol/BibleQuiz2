<?php 
    include("../dbconn.php");

    // 1. 카테고리
    $category = $_POST['Input_Category']; 

    // 2. 섹션
    $section = $_POST['Input_Section'];

    // 3. 문제
    $quiz = $_POST['Input_Quiz'];

    // 4-1. 객관식 답안 1
    $objective[0] = $_POST['Input_Objective1'];

    // 4-2. 객관식 답안 2
    $objective[1] = $_POST['Input_Objective2'];
    
    // 4-3. 객관식 답안 3
    $objective[2] = $_POST['Input_Objective3'];
    
    // 4-4. 객관식 답안 4
    $objective[3] = $_POST['Input_Objective4'];
    
    // 5. 정답
    $answer = $_POST['Input_Answer'];

    // 6. 난이도
    $level = $_POST['Input_Level'];

    // 7. 부가설명
    $addDscp = $_POST['Input_AddDscp'];

    // 8. 레퍼런스
    $reference = $_POST['Input_reference'];

    // $category = 1;
    // $section = 2;
    // $quiz = 'ㅇㅎㅎ';
    // $objective[0]='ㅇㅎㅎ';
    // $objective[1]='ㅇㅎㅎ';
    // $objective[2]='ㅇㅎㅎ';
    // $objective[3]='ㅇㅎㅎ';
    // $level = 1;
    // $answer = 4;
    // $addDscp = 'ㅇㅎㅎ';

    $sql = "INSERT INTO BG_Quiz SET category    = '$category', 
                                    section     = '$section', 
                                    quiz        = '$quiz', 
                                    objective1  = '$objective[0]', 
                                    objective2  = '$objective[1]', 
                                    objective3  = '$objective[2]', 
                                    objective4  = '$objective[3]',
                                    level       = '$level',
                                    answer      = '$answer',
                                    addDscp     = '$addDscp',
                                    reference   = '$reference' ";


    $result = mysqli_query($con, $sql);

    if($result)
    {
        echo("CreateBibleQuizRequestSuccess");
    }
    else
    {
        echo("Fail");
    }

    mysqli_close($con);

?>