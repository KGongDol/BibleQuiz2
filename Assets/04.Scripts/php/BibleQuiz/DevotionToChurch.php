<?php

    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $churchNo = $_POST['Input_ChurchNo'];
    $exp = $_POST['Input_Exp'];
    $score = $_POST['Input_Score'];

    $sql = "SELECT * FROM BG_Church WHERE commu_no = '$churchNo' ";
    $result =mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);

    $curLevel = $row['commu_level'];
    $nextLevel = $curLevel;

    $prevExp = $row['commu_exp'];

    if($curLevel < 5)
        $newExp = $prevExp + $exp;
    else
        $newExp = 0;

    $updateExp = $newExp;

    // 1 -> 2 (50,000 exp)
    if($curLevel == 1)
    {
        if($newExp >= 50000)
        {
            $updateExp = $newExp - 50000;
            $nextLevel = 2;
        }
    }
    // 2 -> 3 (150,000 exp)
    else if($curLevel == 2)
    {
        if($newExp >= 150000)
        {
            $updateExp = $newExp - 150000;
            $nextLevel = 3;
        }
    }
    // 3 -> 4 (450,000 exp)
    else if($curLevel == 3)
    {
        if($newExp >= 450000)
        {
            $updateExp = $newExp - 450000;
            $nextLevel = 4;
        }
    }
    // 4 -> 5 (1,500,000 exp)
    else if($curLevel == 4)
    {
        if($newExp >= 1500000)
        {
            $updateExp = $newExp - 1500000;
            $nextLevel = 5;
        }
    }
    
    $sql = "UPDATE BG_User SET Devotion = Devotion + '$score' WHERE no = '$userNo' ";
    mysqli_query($con,$sql);

    $sql = "UPDATE BG_Church SET commu_level = '$nextLevel', commu_exp ='$updateExp', commu_score = commu_score + '$score' WHERE commu_no = '$churchNo' ";
    $result = mysqli_query($con, $sql);

    echo "Success";
?>