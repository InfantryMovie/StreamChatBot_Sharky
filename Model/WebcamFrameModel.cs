using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RazorLight;



namespace ChatBot_Sharky.Model
{
    public class WebcamFrameModel
    {
        public string Width { get; set; }
        public string Height { get; set; }
        public string Round { get; set; }
        public string BorderWidth { get; set; }
        public string Color { get; set; }

        public async void GenerateHtml()
        {
            try
            {
                var engine = new RazorLightEngineBuilder()
                    .UseMemoryCachingProvider()
                    .Build();

                var template = await File.ReadAllTextAsync("./RazorTemplates/TemplateWebCam.cshtml");
                

                string result = await engine.CompileRenderStringAsync("webcamTemplate", template,this);

                // Сохраните результат в файл или верните
                await File.WriteAllTextAsync("./GeneratedHtmls/webcam.html", result);

                Service.SendMessage("Html файл для вебкамеры сгенерирован");
            }
            catch (Exception ex)
            {

                Service.SendMessage($"Ошибка: {ex.Message}. В WebcamFrameModel.GenerateHtml");
                Service.AddCrashlog(ex);
            }
        }
    }
}
