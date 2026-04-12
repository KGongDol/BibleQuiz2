<?php
    include("../dbconn.php");

    $userNo         = $_POST['Input_UserNo'];
    $userId         = $_POST['Input_Id'];

    $earnTalent     = $_POST['Input_EarnTalent'];
    $earnHeart      = $_POST['Input_EarnHeart'];
    $earnExp        = $_POST['Input_EarnExp'];
    $earnScore      = $_POST['Input_EarnScore'];

    $mission = "$.".$_POST['Input_Mission'];

    $today = date("Y-m-d");

    $sql = "SELECT * FROM BG_User WHERE id = '$userId' AND no = '$userNo' ";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);

    // 경험치 및 레벨 ----------------------------------
    $curLevel = $row['level'];
    
    if($curLevel < 500)
        $exp = $earnExp + $row['exp'];
    else
        $exp = $row['exp'];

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

    // 재화
    $newTalent   = $earnTalent + $row['talent'];
    $newHeart   = $earnHeart + $row['heart'];

    // 금일통계
    $dailyGetTalent = $earnTalent + $row['dailyGetTalent'];
    $dailyGetHeart  = $earnHeart + $row['dailyGetHeart'];

    // 점수
    $dailyScore  = $earnScore  + $row['dailyScore'];
    $weeklyScore = $earnScore  + $row['weeklyScore'];
    $totalScore  = $earnScore  + $row['totalScore'];

    $sql = "UPDATE BG_User SET level  = '$curLevel',
                            exp = '$exp',
                            talent = '$newTalent',
                            heart = '$newHeart',
                            dailyScore  = '$dailyScore',
                            weeklyScore = '$weeklyScore',
                            totalScore = '$totalScore',
                            dailyGetTalent = '$dailyGetTalent',
                            dailyGetHeart = '$dailyGetHeart',
                            Mission = JSON_SET(Mission,'$mission', '$today')
                            WHERE id = '$userId' AND no ='$userNo' ";
    mysqli_query($con, $sql);

    $sql = "SELECT * FROM BG_User WHERE id = '$userId' AND no = '$userNo' ";
    $resultLast = mysqli_query($con, $sql);
    $rowLast = mysqli_fetch_assoc($resultLast);

    $JSON['data'] = $rowLast;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";
    mysqli_close($con);
?>