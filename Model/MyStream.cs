using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace ChatBot_Sharky.Model
{
    public abstract class MyStream
    {
        //теги стрима, например #warface #tarkov и т д
        private List<string> streamTags;
        private DateTime startedTime;
        public DateTime StartedTime
        {
            get { return startedTime; }
            set { startedTime = value; }
        }
        public List<string> StreamTags
        {
            get { return streamTags; }
            set { streamTags = value; }
        }

        public virtual async Task AddStreamTag(List<string> tag)
        {
            /* данный метод должен быть вызван в процессе авторизации стрима на ютуб или другой площадке
             * и передать список тегов стрима/видео/канала смотря какая площадка
             * это нужно чтобы далее мы могли понять, у нас стрим по игре варфейс, тарков, майнкрафт? или в тегах указаны 
             * сразу несколько игр ? в зависимости от этого, некоторые команды в чате будут видоизменяться 
             * например команда #command должна вывести доступные команды, но зачем на стриме по варфейс видеть команды для майна, #zombie и т.д.
             */

            await Task.Run(() =>
            {
                try
                {
                    if (tag == null)
                        return;
                    foreach (string item in tag)
                    {
                        if (item == null)
                            continue;

                        StreamTags.Add(item);

                    }
                }
                catch (Exception ex)
                {
                    Service.AddCrashlog(ex);
                    Service.SendMessage($"ошибка: {ex.Message}. В методе AddStreamTag");
                }
            });

        }
    }
}
