# frozen_string_literal: true

require 'binacle-sites-core'

module Binacle
  module Docs
    module Markup
      # A call, as a badge with its method or status and the path beside it.
      module HttpLines
        include Binacle::SitesCore::Markup

        CALL = /\A(GET|POST|PUT|DELETE) (\S+)\z/

        private

        def badges(call)
          method, path = call.split(' ', 2)
          badge = %(<span class="http-line__badge http-line__badge--plain">#{method}</span>)
          path ? %(#{badge}<span>#{path}</span>) : badge
        end

        def http_line(inner)
          %(<p class="http-line code-block__http-line">#{inner}</p>)
        end

        # After the example heads, which read the call from its code.
        def name_http_lines(fragment)
          fragment.css('p.http-line:not(.code-block__http-line)').each do |line|
            call = line.text.strip.match(CALL)
            raise ArgumentError, "an http-line is `METHOD /path`, not: #{line.text.strip}" unless call

            add_class(line, 'http-line--small')
            line.inner_html = '<span class="http-line__badge"></span><span></span>'
            line.element_children.zip(call.captures) { |part, text| part.content = text }
          end
        end
      end
    end
  end
end
