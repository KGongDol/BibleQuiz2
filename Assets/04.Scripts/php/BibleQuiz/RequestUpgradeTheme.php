<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $userThemeId = $_POST['Input_UserThemeId'];
    $price = $_POST['Input_Price'];
    $payment = $_POST['Input_Payment'];

    $sql = "SELECT * FROM BG_UserTheme WHERE usertheme_no = '$userThemeId' ";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);
    
    $curThemeLevel = $row['usertheme_level'];

    if($curThemeLevel < 5)
    {
        $sql ="SELECT * FROM BG_User WHERE no = '$userNo' ";
        $result = mysqli_query($con, $sql);
        $userData = mysqli_fetch_assoc($result);

        $userTalent = $userData['talent'];
        $userHeart = $userData['heart'];


        if($payment == 0)
        {
            $userMoney = $userTalent;
        }
        else if($payment == 1)
        {
            $userMoney = $userHeart;
        }

        if($userMoney >= $price)
        {
            $result = null;

            // 테마 레벨 증가
            $nextThemeLevel = $curThemeLevel + 1;
            $sql = "UPDATE BG_UserTheme SET usertheme_level = '$nextThemeLevel' WHERE usertheme_no = '$userThemeId' ";
            $result = mysqli_query($con, $sql);

            if($result != null)
            {
                $userMoney -= $price;
                $result = null;

                // 구매후 유저 재화 업데이트
                if($payment == 0)
                {
                    $sql = "UPDATE BG_User SET talent = '$userMoney' WHERE no = '$userNo' ";
                    $result = mysqli_query($con,$sql);
                }
                else if($payment == 1)
                {
                    $sql = "UPDATE BG_User SET heart = '$userMoney' WHERE no = '$userNo' ";
                    $result = mysqli_query($con,$sql);
                }

                if($result != null)
                {
                    echo "Success";
                }
            }
        }
        else
        {
            // 재화부족
        }
    }
?>