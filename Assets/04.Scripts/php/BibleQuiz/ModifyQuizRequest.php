<?php
    include("../dbconn.php");
    $num        = $_POST['Input_num'];

    $category   = $_POST['Input_category'];
    $section    = $_POST['Input_section'];
    $quiz       = $_POST['Input_quiz'];
    $objective1 = $_POST['Input_objective1'];
    $objective2 = $_POST['Input_objective2'];
    $objective3 = $_POST['Input_objective3'];
    $objective4 = $_POST['Input_objective4'];
    $answer     = $_POST['Input_answer'];
    $level      = $_POST['Input_level'];
    $addDscp    = $_POST['Input_addDscp'];
    $reference  = $_POST['Input_reference'];

    $quiz = rtrim($quiz);
    $objective1 = trim($objective1);
    $objective2 = trim($objective2);
    $objective3 = trim($objective3);
    $objective4 = trim($objective4);


    $sql = "UPDATE BG_Quiz SET category     = '$category', 
                               section      = '$section', 
                               quiz         = '$quiz',
                               objective1   = '$objective1',
                               objective2   = '$objective2',
                               objective3   = '$objective3',
                               objective4   = '$objective4',
                               answer       = '$answer',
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