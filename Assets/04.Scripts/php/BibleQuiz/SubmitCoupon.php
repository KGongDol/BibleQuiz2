<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $userId = $_POST['Input_UserId'];
    $serialNo = $_POST['Input_Coupon'];
    
    // $userNo = 1;
    // $userId = 'wjst';
    // $serialNo = "HELLOSOONTA";

    // 해당 시리얼의 쿠폰이 있는지지 조회
    $sql = "SELECT * FROM BG_Coupon WHERE coupon_serial = '$serialNo' ";
    $resultCoupon = mysqli_query($con,$sql);
    $countCoupon = mysqli_num_rows($resultCoupon);

    // 해당 쿠폰을 사용했는지 조회
    if($countCoupon > 0)
    {
        $rowCoupon = mysqli_fetch_assoc($resultCoupon);
        $couponNo = $rowCoupon['coupon_no'];
        
        $sql = "SELECT * FROM BG_User WHERE no = '$userNo' AND id = '$userId' ";

        $resultUserData = mysqli_query($con,$sql);
        $rowUserData = mysqli_fetch_assoc($resultUserData);
        $userCouponData = json_decode($rowUserData['UsedCoupon'], true);
        $usedCount = count($userCouponData['Coupon']);
        
        if($usedCount > 0)
        {
            for($i = 0; $i < $usedCount; $i++)
            {
                if($couponNo == $userCouponData['Coupon'][$i])
                {
                    // 이미 해당 쿠폰을 사용함
                    echo "Already Used";
                    mysqli_close($con);
                    exit();
                }
            }
        }
        //-------------------------------------------------------------------------

        $remain = $rowCoupon['coupon_count'];
        if($remain > -1)
        {
            $jsonData = json_decode($rowCoupon['coupon_reward'],true);

            if(count($jsonData['Talent']) > 0)
            {
                $talent = $jsonData['Talent'][0];
                $sql ="UPDATE BG_User SET talent = talent + $talent WHERE no = '$userNo' AND id = '$userId' ";
                mysqli_query($con,$sql);
            }
            
            if(count($jsonData['Heart']) > 0)
            {
                $heart = $jsonData['Heart'][0];

                $sql ="UPDATE BG_User SET heart = heart + $heart WHERE no = '$userNo' AND id = '$userId' ";
                mysqli_query($con,$sql);
            }

            if(count($jsonData['Cloth']) > 0)
            {
                $clothCount = count($jsonData['Cloth']);
                for($i =0; $i<$clothCount; $i++)
                {
                    $clothId = $jsonData['Cloth'][$i];
                    
                    $sql ="SELECT * FROM BG_UserItem WHERE useritem_ownerid = '$userNo' AND useritem_itemid = '$clothId' ";
                    $clothResult = mysqli_query($con,$sql);
                    $isExistCloth = mysqli_num_rows($clothResult);
                    if($isExist < 1)
                    {
                        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '$clothId', useritem_ownerid = '$userNo', useritem_equip = 0";
                        mysqli_query($con,$sql);
                    }
                }
            }

            if(count($jsonData['Friend']) > 0)
            {
                $friendCount = count($jsonData['Friend']);
                for($i =0; $i<$friendCount; $i++)
                {
                    $friendId = $jsonData['Friend'][$i];

                    $sql = "SELECT * FROM BG_UserFriend WHERE userfriend_friendid ='$friendId' AND userfriend_ownerid ='$userNo' ";
                    $friendResult = mysqli_query($con,$sql);
                    $isExistFriend = mysqli_num_rows($friendResult);

                    if($isExistFriend < 1)
                    {
                        $sql = "SELECT * FROM BG_UserFriend SET userfriend_friendid ='$friendId', userfriend_ownerid ='$userNo', userfriend_level = 1, userfriend_deskindex = -1";
                        mysqli_query($con,$sql);
                    }
                }
            }

            if(count($jsonData['RemoveAd']) > 0)
            {
                $sql = "SELECT * FROM BG_User WHERE no ='$userNo' ";
                $userDataResult = mysqli_query($con,$sql);
                $userDataRow = mysqli_fetch_assoc($userDataResult);

                $isRemoveAd = $userDataRow['RemoveAd'];
                if($isRemoveAd == 0)
                {
                    // 광고 미제거
                    $sql = "UPDATE BG_User SET RemoveAd = 1 WHERE no = '$userNo' AND id = '$userId' ";
                    mysqli_query($con,$sql);
                    echo "RemoveAd";
                }
                else
                {
                    // 이미 광고 제거
                    echo "Alreay Removed";
                    exit;
                }
            }

            // 쿠폰 카운트 감소
            $sql = "UPDATE BG_Coupon SET coupon_count = coupon_count-1 WHERE coupon_serial = '$serialNo' ";
            mysqli_query($con,$sql);

            // 유저 쿠폰 사용 이력 등록
            $sql = "UPDATE BG_User SET UsedCoupon = JSON_ARRAY_APPEND(UsedCoupon, '$.Coupon', '$couponNo' ) WHERE id = '$userId' AND no = '$userNo' ";
            mysqli_query($con,$sql);
            echo "Success";
        }
        else
        {
            // 모두 소진되어 만료된 쿠폰
            echo "Expired Coupon";
        }
    }
    else
    {
        // 존재하지 않는 쿠폰 시리얼
        echo "Wrong Serial";        
    }
?>