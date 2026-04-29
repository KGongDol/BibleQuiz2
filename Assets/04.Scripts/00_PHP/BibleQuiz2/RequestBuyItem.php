<?php
    include("../dbconn.php");

    $userId = $_POST['Input_userId'];
    $itemCount = $_POST['Input_count'];

    for($i = 0; $i < $itemCount; $i++)
    {
        $itemId[$i] = $_POST['Input_item_'.$i];
        $tempStr = $tempStr." item_no = "."'$itemId[$i]'";
        $tempStr2 = $tempStr2." userItem_itemid = "."'$itemId[$i]'";
        
        if($i < $itemCount-1)
        {
            $tempStr = $tempStr." or ";
            $tempStr2 = $tempStr2." or ";
        }
    }

    $sql = "SELECT no, talent, heart FROM BG_User WHERE id = '$userId'";
    $result = mysqli_query($con, $sql);

    if($result != null)
    {
        $userData = mysqli_fetch_assoc($result);
        $userNo = $userData['no'];

        // 유저가 이미 가지고 있는 아이템인지 검사
        $sql = "SELECT * FROM BG_UserItem WHERE $tempStr2 AND useritem_ownerid = '$userNo'";
        $result = mysqli_query($con, $sql);
        $count = mysqli_num_rows($result);
        
        // 겹치는 아이템이 없다면...

        if($count < 1)
        {
            // 구매할 아이템의 정보를 가져옴
            $sql = "SELECT * FROM BG_ItemData WHERE $tempStr";
            $result = mysqli_query($con, $sql);
            $searchCnt = mysqli_num_rows($result);
            
            $talentTotal = 0;
            $heartTotal = 0;

            // 구매할 아이템 가격의 총계를 구함
            for($i =0; $i < $searchCnt; $i++ )
            {
                $items[$i] = mysqli_fetch_assoc($result);
                if($items[$i]['item_payment'] == 0)
                {
                    $talentTotal += $items[$i]['item_price'];
                }
                else if($items[$i]['item_payment'] == 1)
                {
                    $heartTotal += $items[$i]['item_price'];
                }
            }

            // 유저의 재화가 충분한지 검사
            if($userData['talent'] >= $talentTotal && $userData['heart'] >= $heartTotal)
            {
                $resultTalent = $userData['talent'] - $talentTotal;
                $resultHeart = $userData['heart'] - $heartTotal;

                // 아이템 구매
                for($i = 0; $i < $itemCount; $i++)
                {
                    $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '$itemId[$i]', useritem_ownerid = '$userNo' ";
                    mysqli_query($con, $sql);
                }

                // 남은 재화 업데이트
                $sql = "UPDATE BG_User SET talent = '$resultTalent', heart = '$resultHeart' WHERE id = '$userId' ";
                $result = mysqli_query($con, $sql);

                echo "Success";
            }
            else
            {
                echo "Fail (재화 부족)"; // 구매한 아이템의 정보를 제대로 입력하지 못함
            }
        }
        else
        {
            echo "Fail (이미 가지고 있는 아이템) "; // 재화 부족
        }
    }
?>