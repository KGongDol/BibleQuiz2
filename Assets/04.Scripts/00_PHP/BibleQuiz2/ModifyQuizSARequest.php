<?php
    include("../dbconn.php");
    $num        = $_POST['Input_num'];

    $category   = $_POST['Input_category'];
    $section    = $_POST['Input_section'];
    $quiz       = $_POST['Input_quiz'];
    $dummy      = $_POST['Input_Dummy'];
    $answer     = $_POST['Input_Answer'];
    $level      = $_POST['Input_level'];
    $addDscp    = $_POST['Input_addDscp'];
    $reference  = $_POST['Input_reference'];

    $quiz = rtrim($quiz);
    $answer = trim($answer);

    $sql = "UPDATE BG_QuizSA SET category     = '$category', 
                                 section      = '$section', 
                                 quiz         = '$quiz',
                                 answer       = '$answer',
                                 dummy        = '$dummy',
                                 level        = '$level',
                                 addDscp      = '$addDscp',
                                 reference    = '$reference'
                                 WHERE no = '$num' ";
    $result = mysqli_query($con, $sql);

    if($result)
    {
        echo("ModifyQuizSuccess");
    }

    mysqli_close($con);
?>