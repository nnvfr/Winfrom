using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PanelHandingSystem
{
    public static class Com2Mes
    {
        // 工单实体类 
        public class WorkOrder
        {
            public string lot_num = "";             // 批次号码
            public string material_code = "";       // 物料编码
            public int pnlqty = -1;                 // PNL任务总数量

            // 下面这些就是将来要算排版、发给 PLC 和机器人的尺寸数据！
            public float pallet_width = -1;         // 板宽
            public float pallet_length = -1;        // 板高
            public float pallet_thickness = -1;     // 板厚
            public float pallet_weight = -1;        // 板重

            // ⚠️ 核心：这个工单里包含了哪些条码？
            // 扫码枪扫到的码，必须在这个列表里才能放行！
            public List<string> CodeList = new List<string>();

            // 已经处理完的条码记录（防重扫）
            public List<string> CodeListDone = new List<string>();
        }

        // 为了在第四阶段方便测试，我们手写一个“假工单”生成器
        // 后面第五阶段时，我们会把它换成真正的 HTTP 请求去问 MES 拿。
        public static WorkOrder GetMockWorkOrder()
        {
            WorkOrder wo = new WorkOrder();
            wo.lot_num = "TEST_LOT_001";

            wo.pallet_width = 550.5f;
            wo.pallet_length = 420.5f;
            wo.pallet_thickness = 2.0f;
            wo.pallet_weight = 1000.0f;

            // 假装这个工单里有 3 块板子
            wo.CodeList.Add("CODE001");
            wo.CodeList.Add("CODE002");
            wo.CodeList.Add("CODE003");

            return wo;
        }
    }
}
