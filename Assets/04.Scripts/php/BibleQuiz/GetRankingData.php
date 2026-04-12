<?php
    include("../dbconn.php");

    $mode = $_POST["Input_mode"];
    //$mode = "church";
    if($mode == "total")
    {
        $sql = "SELECT commu_name as church, id, nickname, skinColor, eyeColor, lipColor, Gender, totalScore as score, BG_User.no as no FROM BG_Church, BG_User WHERE BG_Church.commu_no = BG_User.church ORDER BY totalScore DESC LIMIT 50";
    }
    else if($mode == "week")
    {
        $sql = "SELECT commu_name as church, id, nickname, skinColor, eyeColor, lipColor, Gender, weeklyScore as score, BG_User.no as no FROM BG_Church, BG_User WHERE BG_Church.commu_no = BG_User.church ORDER BY weeklyScore DESC LIMIT 50";
        
    }
    else if($mode == 'ourCommu')
    {
        $churchNo = $_POST['Input_ChurchNo'];
        $sql ="SELECT 
                U.id, nickname, skinColor, eyeColor, lipColor, Gender, no, totalScore as score, 
                C.commu_name AS church
            FROM 
                BG_User U
            JOIN 
                BG_Church C ON U.church = C.commu_no
            WHERE 
                U.church = '$churchNo' 
            ORDER BY totalScore DESC LIMIT 50";
    }
    else if($mode == 'church')
    {
        $sql = "SELECT * FROM BG_Church WHERE commu_no > 1 ORDER BY commu_score DESC LIMIT 50";
    }

    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    if($mode == "total" || $mode == "week" || $mode == "ourCommu")
    {
        for($i =0; $i < $count; $i++)
        {
            $row[$i] = mysqli_fetch_assoc($result);

            $ownerId = $row[$i]['no'];
            //프로필 이미지 가져오기
            $sql = "SELECT * FROM BG_UserItem, BG_ItemData WHERE BG_UserItem.useritem_itemid = BG_ItemData.item_no AND BG_UserItem.useritem_ownerid = '$ownerId' AND BG_UserItem.useritem_equip = 1 ";
            $result2 = mysqli_query($con, $sql);
            $count2 = mysqli_num_rows($result2);

            for($j =0; $j<$count2; $j++)
            {
                $row2[$j] = mysqli_fetch_assoc($result2);
                //echo $row2[$j]['item_name'];
                $row[$i]['item'][$j] = $row2[$j];
            }
        }
    }

    if($mode == "church")
    {
        for($i =0; $i < $count; $i++)
        {
            $row[$i] = mysqli_fetch_assoc($result);
            if($i < 3)
            {
                $commuLeader = $row[$i]['commu_leaderno'];
                $sql = "SELECT skinColor, eyeColor, lipColor, Gender FROM BG_User WHERE no = '$commuLeader' ";
                $resultLeader = mysqli_query($con, $sql);
                $rowLeader = mysqli_fetch_assoc($resultLeader);
                $row[$i]['leaderBodyInfo'] = $rowLeader;
                
                $sql = "SELECT * FROM BG_UserItem, BG_ItemData WHERE BG_UserItem.useritem_itemid = BG_ItemData.item_no AND BG_UserItem.useritem_ownerid = '$commuLeader' AND BG_UserItem.useritem_equip = 1 ";
                $resultLeaderItem = mysqli_query($con, $sql);
                $count3 = mysqli_num_rows($resultLeaderItem);
                
                for($j =0; $j < $count3; $j++)
                {
                    $rowLeaderItem[$j] = mysqli_fetch_assoc($resultLeaderItem);
                    $row[$i]['leaderItem'][$j] = $rowLeaderItem[$j];
                }
            }
        }
    }

    $JSON['data'] = $row;

    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";

    mysqli_close($con);
?>