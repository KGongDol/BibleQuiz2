<?php
    include("../dbconn.php");

    $userId = $_POST['Input_userid'];
    $themeId = $_POST['Input_themeid'];

    $sql = "SELECT * FROM BG_User WHERE id = '$userId'";
    $result= mysqli_query($con, $sql);
    $row =mysqli_fetch_assoc($result);
    $userNo = $row['no'];
    
    if($result != null)
    {
        $sql = "SELECT * FROM BG_UserTheme WHERE usertheme_themeid = '$themeId' AND usertheme_ownerid = '$userNo' ";
        $resultOverlap = mysqli_query($con,$sql);
        $overlapCount = mysqli_num_rows($resultOverlap);
        if($overlapCount > 0)
        {
            echo "Overlap";
            exit();
            mysqli_close($con);
        }

        $sql = "SELECT * FROM BG_Theme WHERE theme_no = '$themeId'";
        $result2 = mysqli_query($con, $sql);
        if($result2 != null)
        {
            $row2 = mysqli_fetch_assoc($result2);
            $userMoney = 0;
            $payment = -1;
            if($row2['theme_payment'] == 0)
            {
                if($row['talent'] < $row2['theme_price'])
                {
                    // 재화 부족
                    echo "달란트 부족";
                    return;
                }
                else
                {
                    $userMoney = $row['talent'];
                }
            }
            else if($row['theme_payment'] == 1)
            {
                if($row['heart'] < $row2['theme_price'])
                {
                    // 재화부족
                    echo "하트 부족";
                    return;
                }
                else
                {
                    $userMoney = $row['heart'];
                }
            }

            $sql = "INSERT INTO BG_UserTheme SET usertheme_themeid = '$themeId', usertheme_ownerid = '$userNo', usertheme_level = 1, usertheme_equip = 0";
            $result3 = mysqli_query($con, $sql);

            if($result3 != null)
            {
                $remain = $userMoney - $row2['theme_price'];
                if($row2['theme_payment'] == 0)
                {
                    $sql = "UPDATE BG_User SET talent = '$remain' WHERE id = '$userId' ";
                    $result4 = mysqli_query($con, $sql);
                    if($result4 != null)
                        echo "Success";
                }
                else if( $row2['theme_payment'] == 1)
                {
                    $sql = "UPDATE BG_User SET heart = '$remain' WHERE id = '$userId' ";
                    $result4 = mysqli_query($con, $sql);
                    if($result4 != null)
                        echo "Success";
                }
            }
        }
    }

?>