<?php
    include("../dbconn.php");

    $userId = $_POST['Input_UserId'];
    $nickname = $_POST['Input_NickName'];
    $rewardType = $_POST['Input_RewardType'];
    $rewardCount = $_POST['Input_RewardCount'];

    
    if($rewardType == "Talent")
    {
        $sql = "UPDATE BG_User SET talent = talent + '$rewardCount', dailyGetTalent = dailyGetTalent + '$rewardCount' WHERE id = '$userId' AND nickname = '$nickname' ";
        $result =mysqli_query($con, $sql);
    }
    else if($rewardType == "Heart")
    {
        $sql = "UPDATE BG_User SET heart = heart + '$rewardCount', dailyGetHeart = dailyGetHeart + '$rewardCount' WHERE id = '$userId' AND nickname = '$nickname' ";
        $result =mysqli_query($con, $sql);
    }
    else if($rewardType == "Desk")
    {
        $sql = "UPDATE BG_User SET deskCount = deskCount + 1 WHERE id = '$userId' AND nickname = '$nickname' ";
        $result =mysqli_query($con, $sql);
    }

    if($result != null)
    {
        echo "Success";
    }

    mysqli_close($con);
?>