<?php
    include("../dbconn.php");

    $id = trim($_POST['Input_id']);
    $nickName = trim($_POST['Input_nickname']);

    $sql = "SELECT * FROM BG_User WHERE id = '$id' AND nickname ='$nickName' ";
    $result = mysqli_query($con, $sql);

    if(!$result)
    {
        // 아이디가 조회되지 않는 경우
        echo "ID does not exist";
        die("ID does not exist");
    }
    else
    {
        $data  = mysqli_fetch_assoc($result);
        $count = mysqli_num_rows($result);

        $sql = "SELECT COUNT(*)+1 as rank FROM BG_User WHERE totalQuizNum > (SELECT totalQuizNum FROM BG_User WHERE nickname = '$nickName')";
        $result = mysqli_query($con, $sql);
        $totalQuizNum = mysqli_fetch_assoc($result);

        $sql = "SELECT COUNT(*)+1 as rank FROM BG_User WHERE totalScore > (SELECT totalScore FROM BG_User WHERE nickname = '$nickName')";
        $result = mysqli_query($con, $sql);
        $totalScoreRank = mysqli_fetch_assoc($result);

        $sql= "SELECT COUNT(*)+1 as rank FROM BG_User WHERE weeklyQuizNum > (SELECT weeklyQuizNum FROM BG_User WHERE nickname = '$nickName')";
        $result = mysqli_query($con, $sql);
        $weeklyQuizNumRank = mysqli_fetch_assoc($result);

        $sql = "SELECT COUNT(*)+1 as rank FROM BG_User WHERE weeklyScore > (SELECT weeklyScore FROM BG_User WHERE nickname = '$nickName')";
        $result = mysqli_query($con, $sql);
        $weeklyScoreRank = mysqli_fetch_assoc($result);

        $sql = "SELECT COUNT(*)+1 as rank FROM BG_User WHERE MCL > (SELECT MCL FROM BG_User WHERE nickname = '$nickname')";
        $result = mysqli_query($con, $sql);
        $maxCLRank = mysqli_fetch_assoc($result);

        $sql = "SELECT COUNT(*)+1 as rank FROM BG_User WHERE level > (SELECT level FROM BG_User WHERE nickname = '$nickName')";
        $result = mysqli_query($con, $sql);
        $levelRank = mysqli_fetch_assoc($result);

        if($count < 1)
        {
            // 아이디가 조회되지 않는 경우
            echo "ID does not exist";
            die("ID does not exist");
        }
        else
        {
            $JSON['data'] = $data;

            $JSON['data']['totalQuizNumRank'] = $totalQuizNum['rank'];
            $JSON['data']['totalScoreRank'] = $totalScoreRank['rank'];
            $JSON['data']['weeklyQuizNumRank'] = $weeklyQuizNumRank['rank'];
            $JSON['data']['weeklyScoreRank'] = $weeklyScoreRank['rank'];
            $JSON['data']['MCLRank'] = $maxCLRank['rank'];
            $JSON['data']['levelRank'] = $levelRank['rank'];

            $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
            echo $output;
            echo "\n";
            echo "Success";
            
            mysqli_close($con);
        }
    }
?>