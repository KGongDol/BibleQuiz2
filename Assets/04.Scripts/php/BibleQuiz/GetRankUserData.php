<?php
    include('../dbconn.php');

    $nickname = $_POST['Input_NickName'];
    //----------------
    $sql = "SELECT * FROM BG_User WHERE nickname = '$nickname'";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);
    $userNo = $row['no'];
    $church = $row['church'];
    //----------------
    $sql = "SELECT commu_name as church FROM BG_Church WHERE commu_no = '$church' ";
    $result = mysqli_query($con, $sql);
    $row2 = mysqli_fetch_assoc($result);
    $church = $row2['church'];

    //---------------- 총 점수 순위
    $sql = "SELECT COUNT(*)+1 as rank FROM BG_User WHERE totalScore > (SELECT totalScore FROM BG_User WHERE nickname = '$nickname')";
    $result = mysqli_query($con, $sql);
    $totalScoreRank = mysqli_fetch_assoc($result);
    //---------------- 총 푼 문제 수 순위
    $sql = "SELECT COUNT(*)+1 as rank FROM BG_User WHERE totalQuizNum > (SELECT totalQuizNum FROM BG_User WHERE nickname = '$nickname')";
    $result = mysqli_query($con, $sql);
    $totalQuizNum = mysqli_fetch_assoc($result);
    //---------------- 주간 푼 문제 수 순위
    $sql= "SELECT COUNT(*)+1 as rank FROM BG_User WHERE weeklyQuizNum > (SELECT weeklyQuizNum FROM BG_User WHERE nickname = '$nickname')";
    $result = mysqli_query($con, $sql);
    $weeklyQuizNumRank = mysqli_fetch_assoc($result);
    //---------------- 주간 점수 순위
    $sql = "SELECT COUNT(*)+1 as rank FROM BG_User WHERE weeklyScore > (SELECT weeklyScore FROM BG_User WHERE nickname = '$nickname')";
    $result = mysqli_query($con, $sql);
    $weeklyScoreRank = mysqli_fetch_assoc($result);

    // --------------- 의상정보 알아보기
    $sql = "SELECT * FROM BG_UserItem WHERE useritem_ownerid = '$userNo' AND useritem_equip = 1 ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);
    for($i =0; $i<$count; $i++)
    {
        $clothList[$i] = mysqli_fetch_assoc($result);
    }

    $JSON['data'] = $row;
    $JSON['data']['church'] = $church;
    $JSON['data']['cloth'] = $clothList;
    
    // 총 푼 문제
    $JSON['data']['totalQuizNumRank'] = $totalQuizNum['rank'];

    // 총 획득 점수
    $JSON['data']['totalScoreRank'] = $totalScoreRank['rank'];
    
    // 주간 푼 퀴즈 수
    $JSON['data']['weeklyQuizNumRank'] = $weeklyQuizNumRank['rank'];

    // 주간 점수 순위
    $JSON['data']['weeklyScoreRank'] = $weeklyScoreRank['rank'];
    


    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";

    mysqli_close($con);
?>