<?php
    include("../dbconn.php");

    $id     = $_POST['Input_id'];
    $nick   = $_POST['Input_nick'];

    $exp    = $_POST['Input_exp'];
    //$needExp = $_POST['Input_needExp'];

    $talent = $_POST['Input_talent'];
    $score  = $_POST['Input_score'];

    $quizNum = $_POST['Input_quizNum'];
    $cbl = $_POST['Input_chanllengeLevel'];

    $clear = $_POST['Input_clear']; // 1이면 클리어, 0 이면 실패


    $sql = "SELECT * FROM BG_User WHERE id = '$id' AND nickname = '$nick' ";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);



    // 경험치 및 레벨 ----------------------------------
    $curLevel = $row['level'];
    
    if($curLevel < 500)
        $exp = $exp + $row['exp'];

    while(true)
    {
        if($curLevel >= 500) // 최대레벨
            break;

        $sql = "SELECT * FROM BG_Exp WHERE exp_level = '$curLevel' ";
        $result = mysqli_query($con,$sql);
        $expRow = mysqli_fetch_assoc($result);
        $needExp = $expRow['exp_exp'];

        if($exp >= $needExp)
        {
            // 레벨업 경험치를 충족할 경우
            $exp -= $needExp;
            $curLevel++;
        }
        else
        {
            // 레벨업 경험치를 충족하지 못할 경우
            break;
        }
    }

    // 경험치 및 레벨 ----------------------------------

    $newTalent   = $talent + $row['talent'];

    // 금일통계
    $dailyGetTalent = $talent + $row['dailyGetTalent'];
    $dailyQuizNum = $quizNum + $row['dailyQuizNum'];

    // 점수
    $dailyScore  = $score  + $row['dailyScore'];
    $weeklyScore = $score  + $row['weeklyScore'];
    $weeklyQuizNum = $quizNum + $row['weeklyQuizNum'];
    $totalScore  = $score  + $row['totalScore'];
    $totalQuizNum = $quizNum + $row['totalQuizNum'];
    $newCBL = $cbl;
    $newMCL = $row['MCL'];


    if($clear == 1)
    {
        $newCBL++;
    }
    else if($clear == 0)
    {
        if($cbl > 1)
            $newCBL--;
        else
            $newCBL=1;        
    }

    if($newMCL < $newCBL)
    {
        $newMCL = $newCBL;
    }
    
    $sql = "UPDATE BG_User SET level  = '$curLevel',
                               exp = '$exp',
                               talent = '$newTalent',
                               dailyScore  = '$dailyScore',
                               weeklyScore = '$weeklyScore',
                               weeklyQuizNum = '$weeklyQuizNum',
                               totalScore = '$totalScore',
                               totalQuizNum = '$totalQuizNum',
                               dailyGetTalent = '$dailyGetTalent',
                               dailyQuizNum = '$dailyQuizNum',
                               MCL = '$newMCL',
                               CBL = '$newCBL'
                               WHERE id = '$id' AND nickname ='$nick' ";

    $result = mysqli_query($con, $sql);

    if($result)
    {
        echo("UpdateSuccess");
    }
    else
    {
        echo("UpdateFailed");
    }

    mysqli_close($con);
?>